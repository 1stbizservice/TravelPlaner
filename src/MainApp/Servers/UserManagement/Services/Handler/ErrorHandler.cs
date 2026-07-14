using System.Collections;
using System.Collections.Frozen;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using UserManagement.DTOs.Internal;

namespace UserManagement.Services.Handler;

public record AppError(string Code, string Message, string? Field = null);
public record ErrorResult(IReadOnlyList<AppError> Errors);
public static class ErrorResultExtensions
{
    public static IActionResult ToActionResult(this ErrorResult appResult)
    {
        return CastErrors(appResult);
    }

    private static BadRequestObjectResult CastErrors(ErrorResult appResult)
    {
         return new BadRequestObjectResult(new ProblemDetails()
        {
           Status = StatusCodes.Status400BadRequest ,
           Title = "Validation errors",
           Extensions = {["Errors"]= FilterSafe(appResult.Errors)}
        });
    }

    private static IEnumerable<AppError> FilterSafe(IEnumerable<AppError> errors) =>
        errors.Select(
            e=> SafeCodes.Contains(e.Code) ?
            e :
            new AppError("InvalidRequest", "")
            );
}
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, code) = exception switch
        {
            InvalidPayloadException => (400, "InvalidPayload"),
            ValidationException      => (400, "ValidationFailed"),
            UnauthorizedAccessException => (403, "Forbidden"),
            _                        => (500, "InternalError"),
        };
        httpContext.Response.StatusCode = status;
        var payload = new Dictionary<string, string>();
        if (exception is InvalidPayloadException ipe)
        {
            payload = ipe.ModelState.Where(x=>x.Value?.Errors.Count > 0).ToDictionary(x=>x.Key, x=> x.Value?.ToString() ?? "");
        }
        logger.LogError(exception, "Unhandled exception on {Path}: {@Errors}", httpContext.Request.Path, payload);

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails()
        {
            Status = status,
            Title = code,
            Extensions =  {["Errors"]= new[] { new AppError(code, "An error occurred") }}
        }, cancellationToken);
        return true;
    }
}

public static class SafeCodes
{
    private static readonly FrozenSet<string> Values = new[]
    {
        nameof(IdentityErrorDescriber.PasswordTooShort),
        nameof(IdentityErrorDescriber.PasswordRequiresDigit),
        nameof(IdentityErrorDescriber.PasswordRequiresUpper),
        nameof(IdentityErrorDescriber.InvalidEmail),
        nameof(IdentityErrorDescriber.DuplicateEmail),
    }.ToFrozenSet();

    public static bool Contains(string code) => Values.Contains(code);
}