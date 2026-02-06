using VeiculosApi.Domain.Entities;

namespace VeiculosApi.Domain.Repositories;

public interface IVeiculoRepository
{
    Task<Veiculo?> ObterPorIdAsync(Guid id, CancellationToken ct);
    Task<List<Veiculo>> ListarAsync(CancellationToken ct);
    Task AdicionarAsync(Veiculo veiculo, CancellationToken ct);
    Task RemoverAsync(Veiculo veiculo, CancellationToken ct);
    Task SalvarAlteracoesAsync(CancellationToken ct);
}
