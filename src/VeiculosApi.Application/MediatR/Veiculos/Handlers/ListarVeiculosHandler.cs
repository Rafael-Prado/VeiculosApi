using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.MediatR.Veiculos.Queries;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Veiculos.Handlers;

public sealed class ListarVeiculosHandler : IRequestHandler<ListarVeiculosQuery, List<VeiculoDto>>
{
    private readonly IVeiculoService _service;

    public ListarVeiculosHandler(IVeiculoService service) => _service = service;

    public Task<List<VeiculoDto>> Handle(ListarVeiculosQuery request, CancellationToken cancellationToken) =>
        _service.ListarAsync(cancellationToken);
}
