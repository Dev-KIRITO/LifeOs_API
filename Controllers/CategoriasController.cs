using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Models.DTOs.CategoriaDto;
using ToDoList.Services;

namespace ToDoList.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaService _service;
    public CategoriasController(CategoriaService service) => _service = service;
    private Guid GetUsuarioId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync(GetUsuarioId()));

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(Guid id)
    {
        var cat = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        return cat is null ? NotFound(new { message = "Categoria não encontrada." }) : Ok(cat);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CategoriaCreateDto dto)
    {
        var (cat, erro) = await _service.CriarAsync(dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return CreatedAtAction(nameof(BuscarPorId), new { id = cat!.Id }, cat);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, CategoriaUpdateDto dto)
    {
        var (cat, erro) = await _service.AtualizarAsync(id, dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return cat is null ? NotFound(new { message = "Categoria não encontrada." }) : Ok(cat);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var ok = await _service.DeletarAsync(id, GetUsuarioId());
        return ok ? NoContent() : NotFound(new { message = "Categoria não encontrada." });
    }
}
