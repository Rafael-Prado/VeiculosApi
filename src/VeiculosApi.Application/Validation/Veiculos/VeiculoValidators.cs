using FluentValidation;
using VeiculosApi.Application.MediatR.Veiculos.Commands;
using VeiculosApi.Domain.Enums;

namespace VeiculosApi.Application.Validation.Veiculos;

public sealed class AdicionarVeiculoValidator : AbstractValidator<AdicionarVeiculoCommand>
{
    public AdicionarVeiculoValidator()
    {
        RuleFor(x => x.Descricao)
            .NotEmpty().WithMessage("Descrição é obrigatória.")
            .MaximumLength(100).WithMessage("Descrição deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Modelo)
            .NotEmpty().WithMessage("Modelo é obrigatório.")
            .MaximumLength(30).WithMessage("Modelo deve ter no máximo 30 caracteres.");

        RuleFor(x => x.Marca)
            .IsInEnum().WithMessage("Marca inválida.");

        RuleFor(x => x.Valor)
            .GreaterThanOrEqualTo(0).When(x => x.Valor.HasValue)
            .WithMessage("Valor deve ser maior ou igual a 0.");
    }
}

public sealed class AtualizarVeiculoValidator : AbstractValidator<AtualizarVeiculoCommand>
{
    public AtualizarVeiculoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id é obrigatório.");

        Include(new AdicionarVeiculoValidator().CloneForUpdate());
    }
}

internal static class ValidatorExtensions
{
    // Reaproveita regras do "Adicionar" sem duplicar.
    internal static IValidator<AtualizarVeiculoCommand> CloneForUpdate(this AdicionarVeiculoValidator baseValidator)
    {
        var v = new InlineValidator<AtualizarVeiculoCommand>();

        v.RuleFor(x => x.Descricao)
            .NotEmpty().WithMessage("Descrição é obrigatória.")
            .MaximumLength(100).WithMessage("Descrição deve ter no máximo 100 caracteres.");

        v.RuleFor(x => x.Modelo)
            .NotEmpty().WithMessage("Modelo é obrigatório.")
            .MaximumLength(30).WithMessage("Modelo deve ter no máximo 30 caracteres.");

        v.RuleFor(x => x.Marca)
            .IsInEnum().WithMessage("Marca inválida.");

        v.RuleFor(x => x.Valor)
            .GreaterThanOrEqualTo(0).When(x => x.Valor.HasValue)
            .WithMessage("Valor deve ser maior ou igual a 0.");

        return v;
    }
}
