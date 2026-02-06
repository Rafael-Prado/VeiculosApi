using MediatR;
using VeiculosApi.Application.Abstractions;
using VeiculosApi.Domain.Repositories;

namespace VeiculosApi.Application.MediatR.Auth;

public sealed class LoginHandler : IRequestHandler<LoginCommand, string>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IJwtTokenGenerator _tokenGenerator;

    public LoginHandler(IUsuarioRepository usuarios, IJwtTokenGenerator tokenGenerator)
    {
        _usuarios = usuarios;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<string> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var usuario = await _usuarios.ObterPorLoginAsync(request.Login, cancellationToken);

        if (usuario == null ||
            !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
            throw new UnauthorizedAccessException("Login inválido");

        return _tokenGenerator.Generate(usuario);
    }
}
