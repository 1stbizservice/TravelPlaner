using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Controllers;
using UserManagement.Data;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Models.Base;
using UserManagement.Services;
using UserManagement.Services.Extension;
using UserManagement.Services.Handler;
using UserManagement.Utils.Constants;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddNpgsql<UserDbContext>(builder.Configuration.GetConnectionString("Npgsql"));
builder.Services.AddNpgsql<GroupDbContext>(builder.Configuration.GetConnectionString("Npgsql"));

builder.Services.AddIdentityConfigs(builder.Configuration);
builder.Services.AddOptions<JwtSettings>().BindConfiguration("JwtSettings").ValidateOnStart();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthorizationHandler, StrictUserHandler>();
builder.Services.AddAuthenticationWithJwtBearer();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.STRICT,
      new AuthorizationPolicyBuilder().RequireAuthenticatedUser().AddRequirements(new StrictUserRequirement()).Build())
    .AddDefaultPolicy(Policies.SOFT, p=>p.RequireAuthenticatedUser());

// .SetDefaultPolicy(
//     new AuthorizationPolicyBuilder().RequireAuthenticatedUser().AddRequirements(new StrictUserRequirement()).Build()
// );


builder.Services.AddValidatorsFromAssembly(typeof(UserController).Assembly);



var AllowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(Policies.CORS_CLIENT_DEV, policy=>

        policy.WithOrigins(AllowedOrigins).AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());

});
builder.Services.AddScoped<UserService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = (ctx) => throw new InvalidPayloadException(ctx.ModelState);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var userDb = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    userDb.Database.Migrate();
    var groupDb = scope.ServiceProvider.GetRequiredService<GroupDbContext>();
    groupDb.Database.Migrate();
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
app.UseCors(Policies.CORS_CLIENT_DEV);
app.MapControllers();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.Run();


public partial class Program { }
