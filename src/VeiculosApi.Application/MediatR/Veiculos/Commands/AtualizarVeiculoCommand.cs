using MediatR;
using VeiculosApi.Application.Models;
using VeiculosApi.Domain.Enums;

namespace VeiculosApi.Application.MediatR.Veiculos.Commands;

public sealed record AtualizarVeiculoCommand(
    Guid Id,
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor
) : IRequest<VeiculoDto>;
