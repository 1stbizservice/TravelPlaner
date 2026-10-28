namespace Tp.Contracts;

public sealed class EnumerableException<T>(IEnumerable<T> Errors) : Exception {
    public readonly IEnumerable<T> Errors = Errors;

}
public sealed record AppError(string Code, string Message, string? Field = null);

public sealed class ForbiddenException : Exception
{

}