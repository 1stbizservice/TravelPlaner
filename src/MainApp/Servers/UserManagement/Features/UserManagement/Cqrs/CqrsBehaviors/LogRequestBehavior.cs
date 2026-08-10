using MediatR;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Tsp;

namespace Tp.UserManagement.Cqrs.Behaviors;

public class LogRequestBehavior<TRequest, TResponse>(ILogger<LogRequestBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse> where TRequest : class
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var begin = DateTime.UtcNow;
        logger.LogInformation("At: {UtcNow}, Handling request {Name} : {@Request}", begin, typeof(TRequest).Name, request);
        try
        {
            return await next(cancellationToken);
        } catch (Exception)
        {
            var end = DateTime.UtcNow;
            logger.LogError("At: {UtcNow} - take {Delta}, Cannot complete request {Name}", end, (end-begin).Milliseconds, typeof(TRequest).Name);
            throw;
        }
    }
}