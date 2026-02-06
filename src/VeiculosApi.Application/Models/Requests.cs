using VeiculosApi.Domain.Enums;

namespace VeiculosApi.Application.Models;

public sealed record CadastrarUsuarioRequest(string Nome, string Login, string Senha);
public sealed record LoginRequest(string Login, string Senha);

public sealed record CadastrarVeiculoRequest(
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor
);

public sealed record AtualizarVeiculoRequest(
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor
);
