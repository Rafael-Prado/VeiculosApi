using VeiculosApi.Domain.Enums;

namespace VeiculosApi.Application.Models;

public sealed record VeiculoDto(
    Guid Id,
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor
);
