using System.Collections;
using System.Collections.Frozen;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.OpenApi.Extensions;
using Serilog;
using UserManagement.DTOs.Internal;

namespace UserManagement.Services.Handler;

public record AppError(string Code, string Message, string? Field = null);
public record ErrorResult(IReadOnlyList<AppError> Errors);

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, code) = exception switch
        {
            InvalidPayloadException             => (400, "InvalidPayload"),
            ValidationException                 => (400, "ValidationFailed"),
            UnauthorizedAccessException         => (403, "Forbidden"),
            EnumerableException<IdentityError>  => (401, "InvalidUser"),
            _                                   => (500, "InternalError"),
        };
        httpContext.Response.StatusCode = status;
        var payload = new Dictionary<string, string>();
        var appErrors = new List<AppError>();

        if (exception is InvalidPayloadException ipe)
        {
            payload = ipe.ModelState.ToDictionary(x=>x.Key, x=>x.Value?.ValidationState.GetDisplayName() ?? "");
            appErrors.AddRange(ipe.ModelState.Select(x=>new AppError(x.Key.Replace("$.", ""), "Invalid type")));
        }
        if (exception is ValidationException ve)
        {
            payload = ve.Errors.ToDictionary(x=>x.ErrorCode,x=>x.ErrorMessage);
            appErrors.AddRange(ve.Errors.Select(x=> new AppError(x.ErrorCode, x.ErrorMessage, x.PropertyName)));
        }
        if (exception is EnumerableException<IdentityError> ee)
        {
            payload = ee.Errors.ToDictionary(x=>x.Code,x=>x.Description);
            appErrors.AddRange(ee.Errors.Where(x=> SafeCodes.Contains(x.Code)).Select(x=> new AppError(x.Code, x.Description)));
        }
        if (exception is EnumerableException<AppError> ae)
        {
            payload = ae.Errors.ToDictionary(x=>x.Code,x=>x.Message);
            appErrors.AddRange(ae.Errors);
        }
        if (exception is UnauthorizedAccessException ue)
        {
            payload = new Dictionary<string, string>() {[code]=ue.Message};
            if (ue.Message == "UserNotActive") appErrors.Add(new AppError(ue.Message, ""));
        }
        if (code == "500")
        {
            payload["Message"] = exception.Message;
        }
        logger.LogError(exception, "Unhandled exception on {Path}: {@Errors}", httpContext.Request.Path, payload);
        if(appErrors.Count == 0) appErrors.Add(new AppError(code, "An error occurred"));
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails()
        {
            Status = status,
            Title = code,
            Extensions =  {["Errors"]= appErrors}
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
        nameof(IdentityErrorDescriber.PasswordRequiresLower),
        nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric)
    }.ToFrozenSet();

    public static bool Contains(string code) => Values.Contains(code);
}
public sealed class EnumerableException<T>(IEnumerable<T> Errors) : Exception {
    public readonly IEnumerable<T> Errors = Errors;

}
public sealed class InvalidPayloadException(ModelStateDictionary modelState) : Exception
{
    public ModelStateDictionary ModelState => modelState;
}
