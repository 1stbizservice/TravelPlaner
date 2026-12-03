using System.Collections.Frozen;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;


namespace Tp.GlobalExceptionHandler;

public class ForbiddenException(string msg = "") : Exception(msg)
{
}
public sealed class ForbiddenGlobalExceptionHandler(ILogger<ForbiddenGlobalExceptionHandler> logger) : GlobalExceptionHandler<ForbiddenException>(logger)
{
    protected override IEnumerable<AppError> GetAppErrors(ForbiddenException exception)
    {
        return [new AppError("Forbidden", exception.Message)];
    }
    protected override ErrorCodeStatus GetErrorCodeStatus()
    {
        return new ErrorCodeStatus("Forbidden", 403);
    }
}


