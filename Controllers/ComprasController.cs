using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Models.DTOs.ItemCompraDto;
using ToDoList.Services;

namespace ToDoList.Controllers;

[ApiController]
[Route("api/compras")]
[Authorize]
public class ComprasController : ControllerBase
{
    private readonly ItemCompraService _service;
    public ComprasController(ItemCompraService service) => _service = service;
    private Guid GetUsuarioId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync(GetUsuarioId()));

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(Guid id)
    {
        var (dto, forbidden) = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        if (forbidden) return StatusCode(403, new { message = "Acesso negado." });
        return dto is null ? NotFound(new { message = "Item não encontrado." }) : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(ItemCompraCreateDto dto)
    {
        var (item, erro) = await _service.CriarAsync(dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return CreatedAtAction(nameof(BuscarPorId), new { id = item!.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, ItemCompraUpdateDto dto)
    {
        var (item, erro, forbidden) = await _service.AtualizarAsync(id, dto, GetUsuarioId());
        if (forbidden) return StatusCode(403, new { message = "Acesso negado." });
        if (erro != null) return BadRequest(new { message = erro });
        return item is null ? NotFound(new { message = "Item não encontrado." }) : Ok(item);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var (sucesso, forbidden) = await _service.DeletarAsync(id, GetUsuarioId());
        if (forbidden) return StatusCode(403, new { message = "Acesso negado." });
        return sucesso ? NoContent() : NotFound(new { message = "Item não encontrado." });
    }

    [HttpPatch("{id}/comprado")]
    public async Task<IActionResult> AtualizarComprado(Guid id, [FromBody] ItemCompraCompradoDto dto)
    {
        var (item, forbidden, notFound) = await _service.AtualizarCompradoAsync(id, dto.Comprado, GetUsuarioId());
        if (forbidden) return StatusCode(403, new { message = "Acesso negado." });
        if (notFound) return NotFound(new { message = "Item não encontrado." });
        return Ok(item);
    }
}
