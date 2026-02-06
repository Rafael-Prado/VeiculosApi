using VeiculosApi.Application.Abstractions;
using VeiculosApi.Application.Exceptions;
using VeiculosApi.Application.Models;
using VeiculosApi.Domain.Entities;
using VeiculosApi.Domain.Repositories;

namespace VeiculosApi.Application.Services;

public sealed class VeiculoService : IVeiculoService
{
    private readonly IVeiculoRepository _repo;

    public VeiculoService(IVeiculoRepository repo) => _repo = repo;

    public async Task<VeiculoDto> CadastrarAsync(CadastrarVeiculoRequest request, CancellationToken ct)
    {
        var veiculo = new Veiculo
        {
            Descricao = request.Descricao.Trim(),
            Marca = request.Marca,
            Modelo = request.Modelo.Trim(),
            Opcionais = string.IsNullOrWhiteSpace(request.Opcionais) ? null : request.Opcionais.Trim(),
            Valor = request.Valor
        };

        await _repo.AdicionarAsync(veiculo, ct);
        await _repo.SalvarAlteracoesAsync(ct);

        return Map(veiculo);
    }

    public async Task<VeiculoDto> AtualizarAsync(Guid id, AtualizarVeiculoRequest request, CancellationToken ct)
    {
        var veiculo = await _repo.ObterPorIdAsync(id, ct);
        if (veiculo is null)
            throw new NotFoundException("Veículo não encontrado.");

        veiculo.Descricao = request.Descricao.Trim();
        veiculo.Marca = request.Marca;
        veiculo.Modelo = request.Modelo.Trim();
        veiculo.Opcionais = string.IsNullOrWhiteSpace(request.Opcionais) ? null : request.Opcionais.Trim();
        veiculo.Valor = request.Valor;
        veiculo.AtualizadoEm = DateTimeOffset.UtcNow;

        await _repo.SalvarAlteracoesAsync(ct);

        return Map(veiculo);
    }

    public async Task<VeiculoDto> ObterPorIdAsync(Guid id, CancellationToken ct)
    {
        var veiculo = await _repo.ObterPorIdAsync(id, ct);
        if (veiculo is null)
            throw new NotFoundException("Veículo não encontrado.");

        return Map(veiculo);
    }

    public async Task<List<VeiculoDto>> ListarAsync(CancellationToken ct)
    {
        var veiculos = await _repo.ListarAsync(ct);
        return veiculos.Select(Map).ToList();
    }

    public async Task RemoverAsync(Guid id, CancellationToken ct)
    {
        var veiculo = await _repo.ObterPorIdAsync(id, ct);
        if (veiculo is null)
            throw new NotFoundException("Veículo não encontrado.");

        await _repo.RemoverAsync(veiculo, ct);
        await _repo.SalvarAlteracoesAsync(ct);
    }

    private static VeiculoDto Map(Veiculo v) =>
        new(v.Id, v.Descricao, v.Marca, v.Modelo, v.Opcionais, v.Valor);
}
