using MediatR;
using VeiculosApi.Application.MediatR.Usuarios.Commands;
using VeiculosApi.Domain.Repositories;

namespace VeiculosApi.Application.MediatR.Usuarios.Handlers
{
    public sealed class ExcluirUsuarioHandler : IRequestHandler<ExcluirUsuarioCommand>
    {
        private readonly IUsuarioRepository _repo;

        public ExcluirUsuarioHandler(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(ExcluirUsuarioCommand request, CancellationToken cancellationToken)
        {
            var usuario = await _repo.ObterPorIdAsync(request.Id, cancellationToken);
            if (usuario is null)
                throw new KeyNotFoundException("Usuário não encontrado.");
            if (usuario.Login == "admin")
                throw new InvalidOperationException("Não é permitido excluir o usuário admin.");

            await _repo.ExcluirAsync(request.Id);
        }
    }

}
