using Microsoft.Extensions.Logging;
using Tp.Contracts;

namespace Tp.GlobalExceptionHandler
{

    public sealed class EnumerableException<T>(IEnumerable<T> Errors) : Exception {
        public readonly IEnumerable<T> Errors = Errors;

    }
    public sealed record AppError(string Code, string Message, string? Field = null);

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