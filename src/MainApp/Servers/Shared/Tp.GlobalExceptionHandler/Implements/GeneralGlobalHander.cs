using Microsoft.Extensions.Logging;
using Tp.Contracts;

namespace Tp.GlobalExceptionHandler
{
    public sealed class GeneralGlobalExceptionHandler(ILogger<GeneralGlobalExceptionHandler> logger) : GlobalExceptionHandler<Exception>(logger)
    {
        protected override IEnumerable<AppError> GetAppErrors(Exception exception)
        {
            if (exception is EnumerableException<AppError> ae)
            {
                return ae.Errors;
            }
            return [];
        }

        protected override ErrorCodeStatus GetErrorCodeStatus()
        {
            return new ErrorCodeStatus("InternalError", 500);
        }
    }

}