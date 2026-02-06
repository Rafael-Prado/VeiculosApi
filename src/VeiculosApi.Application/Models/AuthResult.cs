namespace VeiculosApi.Application.Models;

public sealed record AuthResult(string AccessToken, string TokenType = "Bearer");
