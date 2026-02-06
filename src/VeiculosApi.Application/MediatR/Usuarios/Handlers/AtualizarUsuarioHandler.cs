using MediatR;
using VeiculosApi.Application.MediatR.Usuarios.Commands;
using VeiculosApi.Domain.Repositories;
namespace VeiculosApi.Application.MediatR.Usuarios.Handlers;

public sealed class AtualizarUsuarioHandler
    : IRequestHandler<AtualizarUsuarioCommand>
{
    private readonly IUsuarioRepository _repo;

    public AtualizarUsuarioHandler(IUsuarioRepository repo)
    {
        _repo = repo;
    }
    public async Task Handle(
        AtualizarUsuarioCommand request,
        CancellationToken cancellationToken)
    {
        var usuario = await _repo.ObterPorIdAsync(request.Id, cancellationToken);
        if (usuario is null)
            throw new KeyNotFoundException("Usuário não encontrado.");

        var existente = await _repo.ObterPorLoginAsync(request.Login, cancellationToken);
        if (existente is not null && existente.Id != request.Id)
            throw new InvalidOperationException("Login já está em uso.");

        usuario.Nome = request.Nome;
        usuario.Login = request.Login;
        usuario.Role = request.Role;

        if (!string.IsNullOrWhiteSpace(request.Senha))
            usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        await _repo.AtualizarAsync(usuario);
    }
}

