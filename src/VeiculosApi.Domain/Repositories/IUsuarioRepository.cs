using VeiculosApi.Domain.Entities;

namespace VeiculosApi.Domain.Repositories;

public interface IUsuarioRepository
{
    Task<bool> LoginExisteAsync(string login, CancellationToken ct);
    Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken ct);
    Task<Usuario?> ObterPorLoginAsync(string login, CancellationToken ct);
    Task AdicionarAsync(Usuario usuario, CancellationToken ct);
    Task SalvarAlteracoesAsync(CancellationToken ct);
    Task AtualizarAsync(Usuario usuario);
    Task ExcluirAsync(Guid id);
}
