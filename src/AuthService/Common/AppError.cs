namespace AuthService.Common;

public sealed record AppError
{
    public required string Code {get;init;}

    public Dictionary<string, object>? Params {get;init;} 

    public string? Field {get;init;}
}

