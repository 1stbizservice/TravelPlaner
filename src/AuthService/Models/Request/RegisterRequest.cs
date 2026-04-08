namespace AuthService.Model;

internal record RegisterRequest(string Email, string Password, string Username);