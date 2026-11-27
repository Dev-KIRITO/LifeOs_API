// Controllers/TarefaController.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Models.DTOs.TarefaDto;
using ToDoList.Services;

namespace ToDoList.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // 👈 Todos os endpoints exigem token
public class TarefaController : ControllerBase
{
    private readonly TarefaService _service;

    public TarefaController(TarefaService service)
    {
        _service = service;
    }

    // Pega o ID do usuário logado direto do token
    private Guid GetUsuarioId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] int? status,
        [FromQuery] int? prioridade,
        [FromQuery] Guid? categoriaId,
        [FromQuery] Guid? projetoId,
        [FromQuery] DateTime? vencimentoAte,
        [FromQuery] bool? concluida,
        [FromQuery] string? search)
    {
        var tarefas = await _service.ListarAsync(
            GetUsuarioId(),
            status.HasValue ? (ToDoList.Models.Enums.StatusTarefa)status.Value : null,
            prioridade.HasValue ? (ToDoList.Models.Enums.PrioridadeTarefa)prioridade.Value : null,
            categoriaId, projetoId, vencimentoAte, concluida, search);
        return Ok(tarefas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(Guid id)
    {
        var tarefa = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        return tarefa is null ? NotFound(new { message = "Tarefa não encontrada." }) : Ok(tarefa);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(TarefaCreateDto dto)
    {
        var (tarefa, erro) = await _service.CriarAsync(dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return CreatedAtAction(nameof(BuscarPorId), new { id = tarefa!.Id }, tarefa);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, TarefaUpdateDto dto)
    {
        var (tarefa, erro) = await _service.AtualizarAsync(id, dto, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return tarefa is null ? NotFound(new { message = "Tarefa não encontrada." }) : Ok(tarefa);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var deletado = await _service.DeletarAsync(id, GetUsuarioId());
        return deletado ? NoContent() : NotFound(new { message = "Tarefa não encontrada." });
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] StatusUpdateDto dto)
    {
        var tarefa = await _service.BuscarPorIdAsync(id, GetUsuarioId());
        if (tarefa is null) return NotFound(new { message = "Tarefa não encontrada." });
        var update = new TarefaUpdateDto
        {
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            Concluida = dto.Status == ToDoList.Models.Enums.StatusTarefa.Concluida,
            Status = dto.Status,
            Prioridade = tarefa.Prioridade,
            DataVencimento = tarefa.DataVencimento,
            CategoriaId = tarefa.CategoriaId,
            ProjetoId = tarefa.ProjetoId,
            Recorrencia = tarefa.Recorrencia,
            RecorrenciaIntervalo = tarefa.RecorrenciaIntervalo
        };
        var (result, erro) = await _service.AtualizarAsync(id, update, GetUsuarioId());
        if (erro != null) return BadRequest(new { message = erro });
        return Ok(result);
    }

    [HttpPost("{id}/duplicar")]
    public async Task<IActionResult> Duplicar(Guid id)
    {
        var clone = await _service.DuplicarAsync(id, GetUsuarioId());
        return clone is null ? NotFound(new { message = "Tarefa não encontrada." }) : CreatedAtAction(nameof(BuscarPorId), new { id = clone.Id }, clone);
    }

    public class StatusUpdateDto
    {
        public ToDoList.Models.Enums.StatusTarefa Status { get; set; }
    }
}