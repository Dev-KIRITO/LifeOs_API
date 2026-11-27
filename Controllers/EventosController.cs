using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Models.DTOs.EventoDto;
using ToDoList.Models.Enums;
using ToDoList.Services;

namespace ToDoList.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventosController : ControllerBase
{
    private readonly EventoService _service;
    public EventosController(EventoService service) => _service = service;
    private Guid GetUsuarioId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] DateTime? de, [FromQuery] DateTime? ate, [FromQuery] int? status)
    {
        StatusEvento? s = status.HasValue ? (StatusEvento)status.Value : null;
        return Ok(await _service.ListarAsync(GetUsuarioId(), de, ate, s));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(Guid id)
    {
        var e = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        return e is null ? NotFound(new { message = "Evento não encontrado." }) : Ok(e);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(EventoCreateDto dto)
    {
        var (e, erro, sobreposicao) = await _service.CriarAsync(dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        if (sobreposicao) Response.Headers.Append("X-Warning", "Evento sobrepõe outro agendado no mesmo horário.");
        return CreatedAtAction(nameof(BuscarPorId), new { id = e!.Id }, e);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, EventoUpdateDto dto)
    {
        var (e, erro) = await _service.AtualizarAsync(id, dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return e is null ? NotFound(new { message = "Evento não encontrado." }) : Ok(e);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var ok = await _service.DeletarAsync(id, GetUsuarioId());
        return ok ? NoContent() : NotFound(new { message = "Evento não encontrado." });
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] StatusEventoDto dto)
    {
        var e = await _service.AtualizarStatusAsync(id, GetUsuarioId(), dto.Status);
        if (e is null) return BadRequest(new { message = "Transição de status inválida ou evento não encontrado. Só Agendado -> Concluido/Cancelado." });
        return Ok(e);
    }

    public class StatusEventoDto
    {
        public StatusEvento Status { get; set; }
    }
}
