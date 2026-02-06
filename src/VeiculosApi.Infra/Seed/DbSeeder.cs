using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VeiculosApi.Domain.Entities;
using VeiculosApi.Infra.Context;

namespace VeiculosApi.Infra.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Em InMemory não existe migração. Garantimos criação.
        await db.Database.EnsureCreatedAsync(ct);

        if (await db.Usuarios.AnyAsync(ct))
            return;

        var admin = new Usuario
        {
            Nome = "Administrador",
            Login = "admin",
            SenhaHash = BCrypt.Net.BCrypt.HashPassword("admin123")
        };

        await db.Usuarios.AddAsync(admin, ct);
        await db.SaveChangesAsync(ct);
    }
}
