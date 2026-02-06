namespace VeiculosApi.Domain.Entities;

public class Usuario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;
}
