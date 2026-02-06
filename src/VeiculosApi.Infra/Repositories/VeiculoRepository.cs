using Microsoft.EntityFrameworkCore;
using VeiculosApi.Domain.Entities;
using VeiculosApi.Domain.Repositories;
using VeiculosApi.Infra.Context;

namespace VeiculosApi.Infra.Repositories;

public class VeiculoRepository : IVeiculoRepository
{
    private readonly AppDbContext _db;

    public VeiculoRepository(AppDbContext db) => _db = db;

    public Task<Veiculo?> ObterPorIdAsync(Guid id, CancellationToken ct) =>
        _db.Veiculos.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Veiculo>> ListarAsync(CancellationToken ct) =>
        _db.Veiculos.OrderByDescending(x => x.CriadoEm).ToListAsync(ct);

    public async Task AdicionarAsync(Veiculo veiculo, CancellationToken ct) =>
        await _db.Veiculos.AddAsync(veiculo, ct);

    public Task RemoverAsync(Veiculo veiculo, CancellationToken ct)
    {
        _db.Veiculos.Remove(veiculo);
        return Task.CompletedTask;
    }

    public Task SalvarAlteracoesAsync(CancellationToken ct) =>
        _db.SaveChangesAsync(ct);
}
