using VeiculosApi.Application.Models;

namespace VeiculosApi.Application.Abstractions;

public interface IVeiculoService
{
    Task<VeiculoDto> CadastrarAsync(CadastrarVeiculoRequest request, CancellationToken ct);
    Task<VeiculoDto> AtualizarAsync(Guid id, AtualizarVeiculoRequest request, CancellationToken ct);
    Task<VeiculoDto> ObterPorIdAsync(Guid id, CancellationToken ct);
    Task<List<VeiculoDto>> ListarAsync(CancellationToken ct);
    Task RemoverAsync(Guid id, CancellationToken ct);
}
