namespace AuthService.Model;

public record RegisterRequest(string Email, string Password, string Username);