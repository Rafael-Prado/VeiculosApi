using Microsoft.EntityFrameworkCore;
using VeiculosApi.Domain.Entities;
using VeiculosApi.Domain.Repositories;
using VeiculosApi.Infra.Context;

namespace VeiculosApi.Infra.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _db;

    public UsuarioRepository(AppDbContext db) => _db = db;

    public Task<bool> LoginExisteAsync(string login, CancellationToken ct) =>
        _db.Usuarios.AnyAsync(x => x.Login == login, ct);

    public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken ct) =>
        _db.Usuarios.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Usuario?> ObterPorLoginAsync(string login, CancellationToken ct) =>
        _db.Usuarios.FirstOrDefaultAsync(x => x.Login == login, ct);

    public async Task AdicionarAsync(Usuario usuario, CancellationToken ct) =>
        await _db.Usuarios.AddAsync(usuario, ct);

    public Task SalvarAlteracoesAsync(CancellationToken ct) =>
        _db.SaveChangesAsync(ct);

    public async Task AtualizarAsync(Usuario usuario)
    {
        _db.Usuarios.Update(usuario);
        await _db.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Guid id)
    {
        var usuario = await _db.Usuarios.FindAsync(id);
        if (usuario is null) return;

        _db.Usuarios.Remove(usuario);
        await _db.SaveChangesAsync();
    }
}
