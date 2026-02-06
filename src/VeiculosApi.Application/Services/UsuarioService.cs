using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.Exceptions;
using VeiculosApi.Application.Models;
using VeiculosApi.Domain.Entities;
using VeiculosApi.Domain.Repositories;

namespace VeiculosApi.Application.Services;

public sealed class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repo;

    public UsuarioService(IUsuarioRepository repo) => _repo = repo;

    public async Task<UsuarioDto> CadastrarAsync(CadastrarUsuarioRequest request, CancellationToken ct)
    {
        if (await _repo.LoginExisteAsync(request.Login, ct))
            throw new ConflictException("Login já cadastrado.");

        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Login = request.Login.Trim(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha)
        };

        await _repo.AdicionarAsync(usuario, ct);
        await _repo.SalvarAlteracoesAsync(ct);

        return new UsuarioDto(usuario.Id, usuario.Nome, usuario.Login);
    }

    public async Task<UsuarioDto> ObterPorIdAsync(Guid id, CancellationToken ct)
    {
        var usuario = await _repo.ObterPorIdAsync(id, ct);
        if (usuario is null)
            throw new NotFoundException("Usuário não encontrado.");

        return new UsuarioDto(usuario.Id, usuario.Nome, usuario.Login);
    }
}
