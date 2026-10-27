using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tp.AuthenGlobalHandler;
using Tp.Contracts;

namespace Tp.GlobalExceptionHandler;

public static class GlobalExceptionHandler {
    public static IServiceCollection TpAddGlobalExceptionHandlers(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<AuthorGlobalExceptionHandler>();
         services.AddExceptionHandler<ForbiddenGlobalExceptionHandler>();
        services.AddExceptionHandler<IdentityGlobalExceptionHandler>();
        services.AddExceptionHandler<PayloadGlobalExceptionHandler>();
        services.AddExceptionHandler<ValidatorGlobaExceptionlHandler>();
        services.AddExceptionHandler<NotFoundGlobalExceptionHandler>();
        services.AddExceptionHandler<GeneralGlobalExceptionHandler>();
        return services;
    }
}

public abstract class GlobalExceptionHandler<EType>(ILogger<GlobalExceptionHandler<EType>> logger) : IExceptionHandler
{
    protected abstract ErrorCodeStatus GetErrorCodeStatus();
    protected abstract IEnumerable<AppError> GetAppErrors(EType exception);

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not EType ee) return false;
        Console.WriteLine($"handled err at {typeof(EType).Name}");

        var codeStatus = this.GetErrorCodeStatus();
        var appErrors = new List<AppError>();
        appErrors.AddRange(this.GetAppErrors(ee));
        if(appErrors.Count == 0) appErrors.Add(new AppError(codeStatus.Code, "An error occurred"));
        httpContext.Response.StatusCode = codeStatus.Status;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails()
        {
            Status = codeStatus.Status,
            Title = codeStatus.Code,
            Extensions =  {["Errors"]= appErrors}
        }, cancellationToken);
        logger.LogError(exception, "{Type} exception on {Path}: {@Errors}", typeof(EType).Name, httpContext.Request.Path, appErrors);
        return true;
    }
}

public sealed record ErrorCodeStatus(string Code, int Status);
