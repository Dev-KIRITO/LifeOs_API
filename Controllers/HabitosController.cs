using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Models.DTOs.HabitoDto;
using ToDoList.Services;

namespace ToDoList.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HabitosController : ControllerBase
{
    private readonly HabitoService _service;
    public HabitosController(HabitoService service) => _service = service;
    private Guid GetUsuarioId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync(GetUsuarioId()));

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(Guid id)
    {
        var h = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        return h is null ? NotFound(new { message = "Hábito não encontrado." }) : Ok(h);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(HabitoCreateDto dto)
    {
        var (h, erro) = await _service.CriarAsync(dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return CreatedAtAction(nameof(BuscarPorId), new { id = h!.Id }, h);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, HabitoUpdateDto dto)
    {
        var (h, erro) = await _service.AtualizarAsync(id, dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return h is null ? NotFound(new { message = "Hábito não encontrado." }) : Ok(h);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var ok = await _service.DeletarAsync(id, GetUsuarioId());
        return ok ? NoContent() : NotFound(new { message = "Hábito não encontrado." });
    }

    [HttpPost("{id}/checkin")]
    public async Task<IActionResult> Checkin(Guid id, HabitoCheckinDto dto)
    {
        var (reg, erro) = await _service.CheckinAsync(id, GetUsuarioId(), dto);
        if (erro == "NOT_FOUND") return NotFound(new { message = "Hábito não encontrado." });
        if (erro != null) return BadRequest(new { message = erro });
        return Ok(reg);
    }

    [HttpDelete("{id}/checkin/{data}")]
    public async Task<IActionResult> RemoverCheckin(Guid id, string data)
    {
        if (!DateOnly.TryParse(data, out var d)) return BadRequest(new { message = "Data inválida. Use YYYY-MM-DD." });
        var res = await _service.RemoverCheckinAsync(id, d, GetUsuarioId());
        return res switch
        {
            null => NotFound(new { message = "Hábito ou registro não encontrado." }),
            true => NoContent(),
            _ => BadRequest()
        };
    }

    [HttpGet("{id}/registros")]
    public async Task<IActionResult> ListarRegistros(Guid id, [FromQuery] string? de, [FromQuery] string? ate)
    {
        DateOnly? deD = de != null && DateOnly.TryParse(de, out var d1) ? d1 : null;
        DateOnly? ateD = ate != null && DateOnly.TryParse(ate, out var d2) ? d2 : null;
        var regs = await _service.ListarRegistrosAsync(id, GetUsuarioId(), deD, ateD);
        // Se hábito não existe, retorna lista vazia; diferenciar com check
        var existe = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        if (existe is null) return NotFound(new { message = "Hábito não encontrado." });
        return Ok(regs);
    }

    [HttpGet("{id}/streak")]
    public async Task<IActionResult> ObterStreak(Guid id)
    {
        var s = await _service.ObterStreakAsync(id, GetUsuarioId());
        return s is null ? NotFound(new { message = "Hábito não encontrado." }) : Ok(s);
    }
}
