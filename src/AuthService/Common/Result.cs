using System.Security.Cryptography.X509Certificates;

public class Result<T>
{
    public T? Value {get;}

    public string ErrorMessage {get;} = string.Empty;

    private Result(T? value, string message)
    {
        Value = value;
        ErrorMessage = message;
    }

    public  Result<T> Success(T value) => new(value, "");

    public Result<T> Failure(string message) => new(default, message);

}