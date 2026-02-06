using FluentValidation;
using VeiculosApi.Application.MediatR.Usuarios.Commands;

namespace VeiculosApi.Application.Validation.Usuarios;

public sealed class AtualizarUsuarioCommandValidator
    : AbstractValidator<AtualizarUsuarioCommand>
{
    public AtualizarUsuarioCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Nome)
            .NotEmpty()
            .MinimumLength(3);

        RuleFor(x => x.Login)
            .NotEmpty()
            .MinimumLength(3);

        When(x => !string.IsNullOrWhiteSpace(x.Senha), () =>
        {
            RuleFor(x => x.Senha!)
                .MinimumLength(6);
        });

        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(r => r is "Admin" or "User")
            .WithMessage("Role deve ser Admin ou User.");
    }
}

