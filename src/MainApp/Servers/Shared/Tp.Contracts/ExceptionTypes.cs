namespace Tp.Contracts;

public sealed class EnumerableException<T>(IEnumerable<T> Errors) : Exception {
    public readonly IEnumerable<T> Errors = Errors;

}
public sealed record AppError(string Code, string Message, string? Field = null);

public class ForbiddenException(string msg = "") : Exception(msg)
{
}

public class TierLimitedException(UserTier tier, AppEntity entity) : ForbiddenException()
{
    public override string Message => $"{tier} User reached max {entity} limit ({AppBoundaries.GetTierLimitByEntity(tier, entity)})";

    public AppEntity AtEntity => entity;

}
