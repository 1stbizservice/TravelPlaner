using System.Collections.Frozen;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;

namespace Tp.GlobalExceptionHandler;

public sealed class AuthorGlobalExceptionHandler(ILogger<AuthorGlobalExceptionHandler> logger) : GlobalExceptionHandler<UnauthorizedAccessException>(logger)
{
    protected override IEnumerable<AppError> GetAppErrors(UnauthorizedAccessException exception)
    {
        if (exception.Message == "UserNotActive") return [new AppError(exception.Message, "")];
        return [new AppError("Unauthorized", "")];
    }
    protected override ErrorCodeStatus GetErrorCodeStatus()
    {
        return new ErrorCodeStatus("Unathorized", 401);
    }
}
