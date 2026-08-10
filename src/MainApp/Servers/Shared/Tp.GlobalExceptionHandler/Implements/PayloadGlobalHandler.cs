using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using Tp.Contracts;

namespace Tp.GlobalExceptionHandler;

public sealed class PayloadGlobalExceptionHandler(ILogger<PayloadGlobalExceptionHandler> logger) : GlobalExceptionHandler<InvalidPayloadException>(logger)
{
    protected override IEnumerable<AppError> GetAppErrors(InvalidPayloadException exception)
    {
        return exception.ModelState.Select(x=>new AppError(x.Key.Replace("$.", ""), "Invalid type"));
    }

    protected override ErrorCodeStatus GetErrorCodeStatus()
    {
        return new ErrorCodeStatus("InvalidPayload", 400);
    }
}



public sealed class InvalidPayloadException(ModelStateDictionary modelState) : Exception
{
    public ModelStateDictionary ModelState => modelState;
}