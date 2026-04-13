using System.Security.Cryptography.X509Certificates;
using AuthService.Common;

public class Result<T>
{
   public T? Value {get;}

   public List<AppError> Errors {get;} = [];

   private Result(T? value, List<AppError>? errors = null)
    {
        Value = value;
        Errors = errors ?? [];
    }

    public static Result<T> Success(T value) => new(value);

    public static Result<T> Failure(AppError error) => new(default, [error]);

    public static Result<T> Failure(List<AppError> errors ) => new(default, errors);

    public static Result<T> Failure(string code, string? field = null, Dictionary<string, object>? @params = null)
    {
        return new (default, [new AppError {Code = code, Field = field, Params = @params }]);
    }

}