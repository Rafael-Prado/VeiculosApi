namespace VeiculosApi.Application.Models
{
    public sealed record AtualizarUsuarioRequest(
        string Nome,
        string Login,
        string? Senha,
        string Role
    );

}
