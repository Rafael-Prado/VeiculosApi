using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.MediatR.Veiculos.Commands;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Veiculos.Handlers;

public sealed class AtualizarVeiculoHandler : IRequestHandler<AtualizarVeiculoCommand, VeiculoDto>
{
    private readonly IVeiculoService _service;

    public AtualizarVeiculoHandler(IVeiculoService service) => _service = service;

    public Task<VeiculoDto> Handle(AtualizarVeiculoCommand request, CancellationToken cancellationToken) =>
        _service.AtualizarAsync(
            request.Id,
            new AtualizarVeiculoRequest(request.Descricao, request.Marca, request.Modelo, request.Opcionais, request.Valor),
            cancellationToken);
}
