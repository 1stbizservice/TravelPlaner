using FluentValidation;
using GroupManagement.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.AuthenScheme;
using Microsoft.OpenApi;
using Tp.AuthenScheme.Policies;
using Tp.UserManagement.DI;
using Tp.UserManagement.Services;
using Tp.UserManagement.Controllers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;
using Tp.AuthenScheme.Services;
using Tp.TripManagement.Data;
using Tp.UserManagement.Services.Handler;
using Tp.UserManagement.Data;
using Tp.Cqrs.Common.Behaviors;
using TP.EF.OrderExtension.Types;
using Tp.GroupManagement.GroupScoped;
using Tp.TripManagement.Services;
using MediatR;
using System.Text.Json.Nodes;
using Tp.TripManagement.Cqrs.Queries;
using Tp.Infras;
using Tp.Infras.Provider;
using Tp.TripManagement.Cqrs.Commands;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

string? connString = builder.Configuration.GetConnectionString("Npgsql");
builder.Services.AddIdentityConfigs(builder.Configuration);
builder.Services.AddNpgsql<UserDbContext>(connString);
builder.Services.AddNpgsql<GroupDbContext>(connString);
builder.Services.AddNpgsql<TripDbContext>(connString);

builder.Services.AddScoped<IGSQueryProvider>((_)=> new SqlViewGroupQueryProvider(connString, "appgroup", "View_AppGroupMembers"));
builder.Services.AddScoped<IGSContext, GSDefaultContext>();


builder.Services.AddAuthenSchemeWithJwt<CookieTokenProvider>(cfg => cfg.UseSoft(true).UseStrict<ActiveUserHandler>());

builder.Services.AddScoped<AuthCookieService>();
builder.Services.AddScoped<ITokenCreationService, TokenCreationService>();
builder.Services.AddHttpContextAccessor();

//Temp monolith publisher-handler
builder.Services.AddScoped<IIntegrationEventHandler<GroupDeleted>, GroupDeletedHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<GroupMembersRemoved>, GroupMemberDeletedHandler>();
builder.Services.AddScoped<IIntegrationEventPublisher, InProcessEventPublisher>();


builder.Services.AddValidatorsFromAssembly(typeof(UserController).Assembly);



var AllowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(AuthenOpt.CORS_CLIENT_DEV, policy=>

        policy.WithOrigins(AllowedOrigins).AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());

});
builder.Services
    .AddMediatR(cfg => {
        cfg.RegisterServicesFromAssemblies(typeof(UserController).Assembly);
    })
    .AddCqrsCommonBehaviors(typeof(UserController).Assembly)
;

builder.Services.TpAddGlobalExceptionHandlers();

builder.Services.AddControllers(
    options=>
    {
        options.ModelBinderProviders.Insert(0, new UtcDateTimeModelBinderProvider());
    }
).ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = (ctx) => throw new InvalidPayloadException(ctx.ModelState);
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddRouting();
builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer((schema, context,ct) =>
    {
        if (context.JsonTypeInfo.Type.IsEnum)
        {
            schema.Type = JsonSchemaType.String;
            schema.Format = null;
            schema.Enum = [.. Enum.GetNames(context.JsonTypeInfo.Type).Select(n => (JsonNode)JsonValue.Create(n)!)];
        }
        if (context.JsonTypeInfo.Type == typeof(SortTerm))
        {
            schema.Type = JsonSchemaType.String;
            schema.Properties?.Clear();
            schema.Required?.Clear();
            schema.Examples =  [JsonValue.Create("-createdAt")];
            schema.Description = "Sort key, prefix with '-' for descending.";
        }
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    var shouldMigrate = app.Configuration.GetValue<bool>("Migrate");
    Console.WriteLine("Migrating");


    if (shouldMigrate)
    {
        using var scope = app.Services.CreateScope();
        var userDb = scope.ServiceProvider.GetRequiredService<UserDbContext>();
        var groupDb = scope.ServiceProvider.GetRequiredService<GroupDbContext>();
        var tripDb = scope.ServiceProvider.GetRequiredService<TripDbContext>();
        userDb.Database.Migrate();
        groupDb.Database.Migrate();
        tripDb.Database.Migrate();
    }


    // var groupProvider = scope.ServiceProvider.GetRequiredService<GroupViewProvider>();
    // await groupProvider.CreateOrReplaceView();
    app.MapOpenApi();

    // app.Use(async (context, next) =>
    // {
    //     if (HttpMethods.IsOptions(context.Request.Method))
    //     {
    //         await next(context);
    //         return;
    //     }
    //     await Task.Delay(3000);
    //     await next(context);
    // });

}
await SeedData.SeedIdentity(app.Services, app.Configuration);
app.UseExceptionHandler();
app.UseCors(AuthenOpt.CORS_CLIENT_DEV);
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<GSMiddleware>();
app.MapControllers();
app.UseHttpsRedirection();
app.Run();


public partial class Program { }
