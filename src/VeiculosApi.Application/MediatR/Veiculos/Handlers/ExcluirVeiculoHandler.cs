using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.MediatR.Veiculos.Commands;

namespace VeiculosApi.Application.MediatR.Veiculos.Handlers;

public sealed class ExcluirVeiculoHandler : IRequestHandler<ExcluirVeiculoCommand, Unit>
{
    private readonly IVeiculoService _service;

    public ExcluirVeiculoHandler(IVeiculoService service) => _service = service;

    public async Task<Unit> Handle(ExcluirVeiculoCommand request, CancellationToken cancellationToken)
    {
        await _service.RemoverAsync(request.Id, cancellationToken);
        return Unit.Value;
    }
}
