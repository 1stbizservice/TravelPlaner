using System.Collections.Frozen;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;


namespace Tp.GlobalExceptionHandler;

public class ForbiddenException(string msg = "", string code ="Forbidden", string? field = null ) : Exception(msg)
{
    public string Code {get;} = code;
    public string? Field {get;} = field;
}
public sealed class ForbiddenGlobalExceptionHandler(ILogger<ForbiddenGlobalExceptionHandler> logger) : GlobalExceptionHandler<ForbiddenException>(logger)
{
    protected override IEnumerable<AppError> GetAppErrors(ForbiddenException exception)
    {
        return [new AppError(exception.Code, exception.Message, exception.Field)];
    }
    protected override ErrorCodeStatus GetErrorCodeStatus()
    {
        return new ErrorCodeStatus("Forbidden", 403);
    }
}


