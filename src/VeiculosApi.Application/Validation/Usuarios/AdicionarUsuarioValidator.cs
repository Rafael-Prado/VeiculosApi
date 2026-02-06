using FluentValidation;
using VeiculosApi.Application.MediatR.Usuarios.Commands;

namespace VeiculosApi.Application.Validation.Usuarios;

public sealed class AdicionarUsuarioValidator : AbstractValidator<AdicionarUsuarioCommand>
{
    public AdicionarUsuarioValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MinimumLength(3).WithMessage("Nome deve ter no mínimo 3 caracteres.");

        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Login é obrigatório.")
            .MinimumLength(3).WithMessage("Login deve ter no mínimo 3 caracteres.");

        RuleFor(x => x.Senha)
            .NotEmpty().WithMessage("Senha é obrigatória.")
            .MinimumLength(6).WithMessage("Senha deve ter no mínimo 6 caracteres.");
    }
}
