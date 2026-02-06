using MediatR;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Veiculos.Queries;

public sealed record ObterVeiculoPorIdQuery(Guid Id) : IRequest<VeiculoDto>;
