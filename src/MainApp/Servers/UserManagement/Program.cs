using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Controllers;
using UserManagement.Data;
using UserManagement.DTOs.Internal;
using UserManagement.Models.App;
using UserManagement.Models.Base;
using UserManagement.Services;
using UserManagement.Services.Handler;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddNpgsql<PDbContext>(builder.Configuration.GetConnectionString("Npgsql"));

builder.Services.AddIdentityConfigs(builder.Configuration);
builder.Services.AddOptions<JwtSettings>().BindConfiguration("JwtSettings").ValidateOnStart();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthorizationHandler, ActiveUserHandler>();
builder.Services.AddAuthenticationWithJwtBearer();
builder.Services.AddAuthorizationBuilder().SetDefaultPolicy(
    new AuthorizationPolicyBuilder().RequireAuthenticatedUser().AddRequirements(new ActiveUserRequirement()).Build()
);


builder.Services.AddValidatorsFromAssembly(typeof(UserController).Assembly);



var AllowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClientDev", policy=>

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
    var db = scope.ServiceProvider.GetRequiredService<PDbContext>();
    db.Database.Migrate();
    app.MapOpenApi();
}
await SeedData.SeedIdentity(app.Services, app.Configuration);
app.UseExceptionHandler();
app.UseCors("AllowClientDev");
app.MapControllers();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
Console.WriteLine("test");
app.Run();


