using MediatR;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Usuarios.Commands;

public sealed record AdicionarUsuarioCommand(
    string Nome,
    string Login,
    string Senha
) : IRequest<UsuarioDto>;
