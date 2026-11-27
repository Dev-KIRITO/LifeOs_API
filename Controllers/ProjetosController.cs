using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Models.DTOs.ProjetoDto;
using ToDoList.Services;

namespace ToDoList.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetosController : ControllerBase
{
    private readonly ProjetoService _service;
    public ProjetosController(ProjetoService service) => _service = service;
    private Guid GetUsuarioId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync(GetUsuarioId()));

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(Guid id)
    {
        var p = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        return p is null ? NotFound(new { message = "Projeto não encontrado." }) : Ok(p);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(ProjetoCreateDto dto)
    {
        var (p, erro) = await _service.CriarAsync(dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return CreatedAtAction(nameof(BuscarPorId), new { id = p!.Id }, p);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, ProjetoUpdateDto dto)
    {
        var (p, erro) = await _service.AtualizarAsync(id, dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return p is null ? NotFound(new { message = "Projeto não encontrado." }) : Ok(p);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var ok = await _service.DeletarAsync(id, GetUsuarioId());
        return ok ? NoContent() : NotFound(new { message = "Projeto não encontrado." });
    }

    [HttpPost("{id}/arquivar")]
    public async Task<IActionResult> Arquivar(Guid id)
    {
        var p = await _service.ArquivarAsync(id, GetUsuarioId(), true);
        return p is null ? NotFound(new { message = "Projeto não encontrado." }) : Ok(p);
    }

    [HttpPost("{id}/desarquivar")]
    public async Task<IActionResult> Desarquivar(Guid id)
    {
        var p = await _service.ArquivarAsync(id, GetUsuarioId(), false);
        return p is null ? NotFound(new { message = "Projeto não encontrado." }) : Ok(p);
    }
}
