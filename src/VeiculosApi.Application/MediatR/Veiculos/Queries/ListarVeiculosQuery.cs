using MediatR;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Veiculos.Queries;

public sealed record ListarVeiculosQuery() : IRequest<List<VeiculoDto>>;
