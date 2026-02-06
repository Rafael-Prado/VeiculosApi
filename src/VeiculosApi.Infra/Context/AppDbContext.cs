using Microsoft.EntityFrameworkCore;
using VeiculosApi.Domain.Entities;

namespace VeiculosApi.Infra.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Nome).IsRequired().HasMaxLength(200);
            b.Property(x => x.Login).IsRequired().HasMaxLength(50);
            b.Property(x => x.SenhaHash).IsRequired().HasMaxLength(200);

            // Para InMemory, isso ainda funciona como índice lógico no EF.
            b.HasIndex(x => x.Login).IsUnique();
            b.HasData(new Usuario
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Nome = "Administrador",
                Login = "admin",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin"
            });
        });

        modelBuilder.Entity<Veiculo>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Descricao).IsRequired().HasMaxLength(100);
            b.Property(x => x.Modelo).IsRequired().HasMaxLength(30);
            b.Property(x => x.Marca).IsRequired();
            b.Property(x => x.Opcionais).HasMaxLength(500);
            b.Property(x => x.Valor).HasPrecision(18, 2);
        });
    }
}
