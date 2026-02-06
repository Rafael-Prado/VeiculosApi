using MediatR;

namespace VeiculosApi.Application.MediatR.Usuarios.Commands
{
    public sealed record AtualizarUsuarioCommand(
        Guid Id,
        string Nome,
        string Login,
        string? Senha,
        string Role
    ) : IRequest;
}
