using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeiculosApi.Application.MediatR.Usuarios.Commands;
using VeiculosApi.Application.MediatR.Usuarios.Queries;
using VeiculosApi.Application.Models;

namespace VeiculosApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsuariosController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsuariosController(IMediator mediator) => _mediator = mediator;

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Cadastrar([FromBody] CadastrarUsuarioRequest request, CancellationToken ct)
    {
        var usuario = await _mediator.Send(new AdicionarUsuarioCommand(request.Nome, request.Login, request.Senha), ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, usuario);
       
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> ObterPorId([FromRoute] Guid id, CancellationToken ct)
    {
        var usuario = await _mediator.Send(new ObterUsuarioPorIdQuery(id), ct);
        return Ok(usuario);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarUsuarioRequest request, CancellationToken ct)
    {
        await _mediator.Send(new AtualizarUsuarioCommand(id, request.Nome, request.Login, request.Senha, request.Role), ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new ExcluirUsuarioCommand(id), ct);
        return NoContent();
    }

}
