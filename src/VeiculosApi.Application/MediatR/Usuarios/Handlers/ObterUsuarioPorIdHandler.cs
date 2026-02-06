using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.MediatR.Usuarios.Queries;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Usuarios.Handlers;

public sealed class ObterUsuarioPorIdHandler : IRequestHandler<ObterUsuarioPorIdQuery, UsuarioDto>
{
    private readonly IUsuarioService _service;

    public ObterUsuarioPorIdHandler(IUsuarioService service) => _service = service;

    public Task<UsuarioDto> Handle(ObterUsuarioPorIdQuery request, CancellationToken cancellationToken) =>
        _service.ObterPorIdAsync(request.Id, cancellationToken);
}
