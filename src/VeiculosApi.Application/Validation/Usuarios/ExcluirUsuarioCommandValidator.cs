using FluentValidation;
using VeiculosApi.Application.MediatR.Usuarios.Commands;

namespace VeiculosApi.Application.Validation.Usuarios
{
    

    public sealed class ExcluirUsuarioCommandValidator : AbstractValidator<ExcluirUsuarioCommand>
    {
        public ExcluirUsuarioCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }

}
