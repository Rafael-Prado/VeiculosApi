using MediatR;

namespace VeiculosApi.Application.MediatR.Veiculos.Commands;

public sealed record ExcluirVeiculoCommand(Guid Id) : IRequest<Unit>;
