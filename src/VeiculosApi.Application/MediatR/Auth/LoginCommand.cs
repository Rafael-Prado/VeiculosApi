using MediatR;

namespace VeiculosApi.Application.MediatR.Auth;

public sealed record LoginCommand(string Login, string Senha) : IRequest<string>;
