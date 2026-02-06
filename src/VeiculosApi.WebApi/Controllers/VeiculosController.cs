using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeiculosApi.Application.MediatR.Veiculos.Commands;
using VeiculosApi.Application.MediatR.Veiculos.Queries;
using VeiculosApi.Application.Models;

namespace VeiculosApi.WebApi.Controllers;

[ApiController]
[Authorize(Roles = "Admin,User")]
[Route("api/[controller]")]
public sealed class VeiculosController : ControllerBase
{
    private readonly IMediator _mediator;

    public VeiculosController(IMediator mediator) => _mediator = mediator;

    /// <summary>Cadastra um veículo.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(VeiculoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<VeiculoDto>> Cadastrar([FromBody] CadastrarVeiculoRequest request, CancellationToken ct)
    {
        var veiculo = await _mediator.Send(new AdicionarVeiculoCommand(
            request.Descricao, request.Marca, request.Modelo, request.Opcionais, request.Valor), ct);

        return CreatedAtAction(nameof(ObterPorId), new { id = veiculo.Id }, veiculo);
    }

    /// <summary>Atualiza um veículo.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoDto>> Atualizar([FromRoute] Guid id, [FromBody] AtualizarVeiculoRequest request, CancellationToken ct)
    {
        var veiculo = await _mediator.Send(new AtualizarVeiculoCommand(
            id, request.Descricao, request.Marca, request.Modelo, request.Opcionais, request.Valor), ct);

        return Ok(veiculo);
    }

    /// <summary>Obtém veículo por Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoDto>> ObterPorId([FromRoute] Guid id, CancellationToken ct)
    {
        var veiculo = await _mediator.Send(new ObterVeiculoPorIdQuery(id), ct);
        return Ok(veiculo);
    }

    /// <summary>Lista veículos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<VeiculoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<VeiculoDto>>> Listar(CancellationToken ct)
    {
        var veiculos = await _mediator.Send(new ListarVeiculosQuery(), ct);
        return Ok(veiculos);
    }

    /// <summary>Remove veículo.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover([FromRoute] Guid id, CancellationToken ct)
    {
        await _mediator.Send(new ExcluirVeiculoCommand(id), ct);
        return NoContent();
    }
}
