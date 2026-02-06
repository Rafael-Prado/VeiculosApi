using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.MediatR.Veiculos.Queries;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Veiculos.Handlers;

public sealed class ObterVeiculoPorIdHandler : IRequestHandler<ObterVeiculoPorIdQuery, VeiculoDto>
{
    private readonly IVeiculoService _service;

    public ObterVeiculoPorIdHandler(IVeiculoService service) => _service = service;

    public Task<VeiculoDto> Handle(ObterVeiculoPorIdQuery request, CancellationToken cancellationToken) =>
        _service.ObterPorIdAsync(request.Id, cancellationToken);
}
