using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.Abstractions;

public interface IUsuarioService
{
    Task<UsuarioDto> CadastrarAsync(CadastrarUsuarioRequest request, CancellationToken ct);
    Task<UsuarioDto> ObterPorIdAsync(Guid id, CancellationToken ct);
}
