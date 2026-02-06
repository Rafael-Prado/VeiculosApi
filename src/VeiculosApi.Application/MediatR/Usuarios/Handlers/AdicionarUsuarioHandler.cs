using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.MediatR.Usuarios.Commands;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Usuarios.Handlers;

public sealed class AdicionarUsuarioHandler : IRequestHandler<AdicionarUsuarioCommand, UsuarioDto>
{
    private readonly IUsuarioService _service;

    public AdicionarUsuarioHandler(IUsuarioService service) => _service = service;

    public Task<UsuarioDto> Handle(AdicionarUsuarioCommand request, CancellationToken cancellationToken) =>
        _service.CadastrarAsync(new CadastrarUsuarioRequest(request.Nome, request.Login, request.Senha), cancellationToken);
}
