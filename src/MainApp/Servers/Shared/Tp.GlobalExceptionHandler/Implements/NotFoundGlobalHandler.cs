using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using Tp.Contracts;

namespace Tp.GlobalExceptionHandler;

public sealed class NotFoundGlobalExceptionHandler(ILogger<NotFoundGlobalExceptionHandler> logger) : GlobalExceptionHandler<NotFoundException>(logger)
{

    protected override ErrorCodeStatus GetErrorCodeStatus()
    {
        return new ErrorCodeStatus("NotFound", 404);
    }

    protected override IEnumerable<AppError> GetAppErrors(NotFoundException exception)
    {
        return [new AppError("", exception.Message, exception.Target)];
    }
}



public sealed class NotFoundException(string target) : Exception($"{target} Not Found")
{
    public string Target {get => target;}
}