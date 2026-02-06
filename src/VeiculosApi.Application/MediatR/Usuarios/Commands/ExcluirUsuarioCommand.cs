using MediatR;

namespace VeiculosApi.Application.MediatR.Usuarios.Commands
{
    public sealed record ExcluirUsuarioCommand(Guid Id) : IRequest;
}
