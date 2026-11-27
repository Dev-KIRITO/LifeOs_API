using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.EventoDto;
using ToDoList.Models.Enums;

namespace ToDoList.Services;

public class EventoService
{
    private readonly AppDbContext _context;
    public EventoService(AppDbContext context) => _context = context;

    public async Task<List<EventoResponseDto>> ListarAsync(Guid usuarioId, DateTime? de = null, DateTime? ate = null, StatusEvento? status = null)
    {
        var q = _context.Eventos.Where(e => e.UsuarioId == usuarioId);
        if (de.HasValue) q = q.Where(e => e.DataInicio >= de.Value);
        if (ate.HasValue) q = q.Where(e => e.DataInicio <= ate.Value);
        if (status.HasValue) q = q.Where(e => e.Status == status.Value);
        return await q.OrderBy(e => e.DataInicio).Select(e => e.ToResponse()).ToListAsync();
    }

    public async Task<EventoResponseDto?> BuscarPorIdAsync(Guid id, Guid usuarioId) =>
        (await _context.Eventos.FirstOrDefaultAsync(e => e.Id == id && e.UsuarioId == usuarioId))?.ToResponse();

    public async Task<(EventoResponseDto? dto, string? erro, bool temSobreposicao)> CriarAsync(EventoCreateDto dto, Guid usuarioId)
    {
        var validacao = Validar(dto.DataInicio, dto.DataFim, dto.IsDiaInteiro, dto.LembreteMinutosAntes, dto.Recorrente, dto.Recorrencia, dto.RecorrenciaIntervalo);
        if (validacao != null) return (null, validacao, false);

        var entity = dto.ToEntity(usuarioId);
        if (entity.IsDiaInteiro)
        {
            var d = entity.DataInicio.Date;
            entity.DataInicio = d;
            entity.DataFim = d.AddDays(1).AddTicks(-1);
        }

        bool sobreposicao = await _context.Eventos.AnyAsync(e =>
            e.UsuarioId == usuarioId && e.Status == StatusEvento.Agendado &&
            e.DataInicio < entity.DataFim && e.DataFim > entity.DataInicio);

        _context.Eventos.Add(entity);
        await _context.SaveChangesAsync();
        return (entity.ToResponse(), null, sobreposicao);
    }

    public async Task<(EventoResponseDto? dto, string? erro)> AtualizarAsync(Guid id, EventoUpdateDto dto, Guid usuarioId)
    {
        var e = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (e is null) return (null, null);
        var validacao = Validar(dto.DataInicio, dto.DataFim, dto.IsDiaInteiro, dto.LembreteMinutosAntes, dto.Recorrente, dto.Recorrencia, dto.RecorrenciaIntervalo);
        if (validacao != null) return (null, validacao);

        e.Titulo = dto.Titulo.Trim();
        e.Descricao = dto.Descricao?.Trim();
        e.Local = dto.Local?.Trim();
        e.DataInicio = dto.DataInicio.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(dto.DataInicio, DateTimeKind.Utc) : dto.DataInicio.ToUniversalTime();
        e.DataFim = dto.DataFim.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(dto.DataFim, DateTimeKind.Utc) : dto.DataFim.ToUniversalTime();
        if (dto.IsDiaInteiro)
        {
            var d = e.DataInicio.Date;
            e.DataInicio = d;
            e.DataFim = d.AddDays(1).AddTicks(-1);
        }
        e.IsDiaInteiro = dto.IsDiaInteiro;
        e.Status = dto.Status;
        e.Cor = dto.Cor ?? e.Cor;
        e.LembreteMinutosAntes = dto.LembreteMinutosAntes;
        e.Recorrente = dto.Recorrente;
        e.Recorrencia = dto.Recorrencia;
        e.RecorrenciaIntervalo = dto.RecorrenciaIntervalo;
        e.AtualizadoEm = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return (e.ToResponse(), null);
    }

    public async Task<bool> DeletarAsync(Guid id, Guid usuarioId)
    {
        var e = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (e is null) return false;
        _context.Eventos.Remove(e);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<EventoResponseDto?> AtualizarStatusAsync(Guid id, Guid usuarioId, StatusEvento novo)
    {
        var e = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (e is null) return null;
        if (e.Status != StatusEvento.Agendado) return null; // só permite sair de Agendado
        e.Status = novo;
        e.AtualizadoEm = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return e.ToResponse();
    }

    private static string? Validar(DateTime inicio, DateTime fim, bool diaInteiro, int? lembrete, bool recorrente, RecorrenciaTipo? rec, int? intervalo)
    {
        if (fim <= inicio) return "DataFim deve ser maior que DataInicio.";
        if (!diaInteiro && (fim - inicio).TotalMinutes < 5) return "Duração mínima é 5 minutos.";
        if (!diaInteiro && (fim - inicio).TotalHours > 24) return "Duração máxima é 24h (use IsDiaInteiro).";
        if (lembrete.HasValue && (lembrete < 5 || lembrete > 1440)) return "Lembrete deve ser entre 5 e 1440 minutos.";
        if (recorrente && rec.HasValue && rec != RecorrenciaTipo.Nenhuma && !intervalo.HasValue) return "Recorrência exige RecorrenciaIntervalo.";
        if (intervalo.HasValue && intervalo < 1) return "RecorrenciaIntervalo deve ser >= 1.";
        return null;
    }
}
