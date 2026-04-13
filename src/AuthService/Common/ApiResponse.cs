namespace AuthService.Common;

public sealed class ApiResponse<T>
{
    public T? Data {get;init;}

    public List<AppError>? Errors {get; init;}
    
}
