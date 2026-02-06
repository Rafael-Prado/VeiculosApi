using VeiculosApi.Domain.Enums;

namespace VeiculosApi.Domain.Entities;

public class Veiculo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Descricao { get; set; } = string.Empty;
    public Marca Marca { get; set; }
    public string Modelo { get; set; } = string.Empty;

    public string? Opcionais { get; set; }
    public decimal? Valor { get; set; }

    public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? AtualizadoEm { get; set; }
}
