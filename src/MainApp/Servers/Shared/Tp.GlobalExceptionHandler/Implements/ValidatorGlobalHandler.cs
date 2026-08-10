using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tp.Contracts;

namespace Tp.GlobalExceptionHandler;

public class ValidatorGlobaExceptionlHandler(ILogger<ValidatorGlobaExceptionlHandler> logger) : GlobalExceptionHandler<ValidationException>(logger)
{
    protected override IEnumerable<AppError> GetAppErrors(ValidationException exception)
    {
        return exception.Errors.Select(x=> new AppError(x.ErrorCode, x.ErrorMessage, x.PropertyName));
    }
    protected override ErrorCodeStatus GetErrorCodeStatus()
    {
        return new ErrorCodeStatus("ValidationFailed", 400);
    }
}
