using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.MediatR.Veiculos.Commands;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Veiculos.Handlers;

public sealed class AdicionarVeiculoHandler : IRequestHandler<AdicionarVeiculoCommand, VeiculoDto>
{
    private readonly IVeiculoService _service;

    public AdicionarVeiculoHandler(IVeiculoService service) => _service = service;

    public Task<VeiculoDto> Handle(AdicionarVeiculoCommand request, CancellationToken cancellationToken) =>
        _service.CadastrarAsync(
            new CadastrarVeiculoRequest(request.Descricao, request.Marca, request.Modelo, request.Opcionais, request.Valor),
            cancellationToken);
}
