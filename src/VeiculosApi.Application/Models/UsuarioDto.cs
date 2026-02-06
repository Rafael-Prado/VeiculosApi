namespace VeiculosApi.Application.Models;

public sealed record UsuarioDto(
    Guid Id,
    string Nome,
    string Login
);
