using MediatR;
using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.MediatR.Usuarios.Queries;

public sealed record ObterUsuarioPorIdQuery(Guid Id) : IRequest<UsuarioDto>;
