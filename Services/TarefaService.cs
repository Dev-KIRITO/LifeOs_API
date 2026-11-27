using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.TarefaDto;
using ToDoList.Models.Entities;
using ToDoList.Models.Enums;

namespace ToDoList.Services;

public class TarefaService
{
    private readonly AppDbContext _context;

    public TarefaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TarefaResponseDto>> ListarAsync(Guid usuarioId, StatusTarefa? status = null, PrioridadeTarefa? prioridade = null, Guid? categoriaId = null, Guid? projetoId = null, DateTime? vencimentoAte = null, bool? concluida = null, string? search = null)
    {
        var query = _context.Tarefas.Where(t => t.UsuarioId == usuarioId);

        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (prioridade.HasValue) query = query.Where(t => t.Prioridade == prioridade.Value);
        if (categoriaId.HasValue) query = query.Where(t => t.CategoriaId == categoriaId.Value);
        if (projetoId.HasValue) query = query.Where(t => t.ProjetoId == projetoId.Value);
        if (vencimentoAte.HasValue) query = query.Where(t => t.DataVencimento != null && t.DataVencimento <= vencimentoAte.Value);
        if (concluida.HasValue) query = query.Where(t => t.Concluida == concluida.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(t => t.Titulo.ToLower().Contains(s) || (t.Descricao != null && t.Descricao.ToLower().Contains(s)));
        }

        return await query.OrderByDescending(t => t.DataCriacao).Select(t => t.ToResponse()).ToListAsync();
    }

    public async Task<TarefaResponseDto?> BuscarPorIdAsync(Guid id, Guid usuarioId)
    {
        var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);
        return tarefa?.ToResponse();
    }

    public async Task<(TarefaResponseDto? dto, string? erro)> CriarAsync(TarefaCreateDto dto, Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo))
            return (null, "Título é obrigatório.");

        var tituloNorm = dto.Titulo.Trim().ToLower();
        var duplicada = await _context.Tarefas.AnyAsync(t =>
            t.UsuarioId == usuarioId &&
            t.Titulo.ToLower() == tituloNorm &&
            t.Status != StatusTarefa.Cancelada &&
            t.DataCriacao >= DateTime.UtcNow.AddDays(-30));
        if (duplicada)
            return (null, "Já existe uma tarefa com esse título nos últimos 30 dias.");

        if (dto.CategoriaId.HasValue)
        {
            var catOk = await _context.Categorias.AnyAsync(c => c.Id == dto.CategoriaId.Value && c.UsuarioId == usuarioId);
            if (!catOk) return (null, "Categoria não encontrada.");
        }
        if (dto.ProjetoId.HasValue)
        {
            var proj = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == dto.ProjetoId.Value && p.UsuarioId == usuarioId);
            if (proj == null) return (null, "Projeto não encontrado.");
            if (proj.ArquivadoEm != null) return (null, "Projeto arquivado não aceita novas tarefas.");
        }
        if (dto.Recorrencia.HasValue && dto.Recorrencia != RecorrenciaTipo.Nenhuma && !dto.RecorrenciaIntervalo.HasValue)
            return (null, "Recorrência exige RecorrenciaIntervalo.");
        if (dto.RecorrenciaIntervalo.HasValue && dto.RecorrenciaIntervalo.Value < 1)
            return (null, "RecorrenciaIntervalo deve ser >= 1.");

        var tarefa = dto.ToEntity(usuarioId);
        // Validar DataVencimento se houver
        if (tarefa.DataVencimento.HasValue && tarefa.DataVencimento.Value < DateTime.UtcNow.Date)
        {
            // permite vencimento hoje, mas não no passado distante — apenas aviso; não bloqueia
        }

        _context.Tarefas.Add(tarefa);
        await _context.SaveChangesAsync();
        return (tarefa.ToResponse(), null);
    }

    public async Task<(TarefaResponseDto? dto, string? erro)> AtualizarAsync(Guid id, TarefaUpdateDto dto, Guid usuarioId)
    {
        var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);
        if (tarefa is null) return (null, null);

        if (dto.CategoriaId.HasValue)
        {
            var catOk = await _context.Categorias.AnyAsync(c => c.Id == dto.CategoriaId.Value && c.UsuarioId == usuarioId);
            if (!catOk) return (null, "Categoria não encontrada.");
        }
        if (dto.ProjetoId.HasValue)
        {
            var proj = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == dto.ProjetoId.Value && p.UsuarioId == usuarioId);
            if (proj == null) return (null, "Projeto não encontrado.");
            if (proj.ArquivadoEm != null) return (null, "Projeto arquivado não aceita tarefas.");
        }
        if (dto.Recorrencia.HasValue && dto.Recorrencia != RecorrenciaTipo.Nenhuma && !dto.RecorrenciaIntervalo.HasValue && tarefa.RecorrenciaIntervalo == null)
            return (null, "Recorrência exige RecorrenciaIntervalo.");

        tarefa.Titulo = dto.Titulo.Trim();
        tarefa.Descricao = dto.Descricao?.Trim();

        // Compatibilidade: Concluida <-> Status
        if (dto.Status.HasValue)
        {
            tarefa.Status = dto.Status.Value;
            tarefa.Concluida = dto.Status.Value == StatusTarefa.Concluida;
        }
        else
        {
            // front legado enviou apenas Concluida
            tarefa.Concluida = dto.Concluida;
            tarefa.Status = dto.Concluida ? StatusTarefa.Concluida : StatusTarefa.Pendente;
        }

        if (dto.Prioridade.HasValue) tarefa.Prioridade = dto.Prioridade.Value;
        tarefa.DataVencimento = dto.DataVencimento;
        tarefa.CategoriaId = dto.CategoriaId;
        tarefa.ProjetoId = dto.ProjetoId;
        if (dto.Recorrencia.HasValue) tarefa.Recorrencia = dto.Recorrencia.Value;
        if (dto.RecorrenciaIntervalo.HasValue) tarefa.RecorrenciaIntervalo = dto.RecorrenciaIntervalo;

        // DataConclusao sync
        if (tarefa.Status == StatusTarefa.Concluida && tarefa.DataConclusao == null)
            tarefa.DataConclusao = DateTime.UtcNow;
        else if (tarefa.Status != StatusTarefa.Concluida)
            tarefa.DataConclusao = null;

        tarefa.AtualizadaEm = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Recorrência: ao concluir, clonar próxima
        if (tarefa.Status == StatusTarefa.Concluida && tarefa.Recorrencia != RecorrenciaTipo.Nenhuma && tarefa.RecorrenciaIntervalo.HasValue)
        {
            await ClonarRecorrencia(tarefa);
        }

        return (tarefa.ToResponse(), null);
    }

    public async Task<bool> DeletarAsync(Guid id, Guid usuarioId)
    {
        var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);
        if (tarefa is null) return false;
        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<TarefaResponseDto?> DuplicarAsync(Guid id, Guid usuarioId)
    {
        var orig = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);
        if (orig is null) return null;
        var clone = new Tarefa
        {
            Id = Guid.NewGuid(),
            Titulo = orig.Titulo + " (cópia)",
            Descricao = orig.Descricao,
            UsuarioId = usuarioId,
            DataCriacao = DateTime.UtcNow,
            AtualizadaEm = DateTime.UtcNow,
            Status = StatusTarefa.Pendente,
            Concluida = false,
            Prioridade = orig.Prioridade,
            DataVencimento = orig.DataVencimento,
            CategoriaId = orig.CategoriaId,
            ProjetoId = orig.ProjetoId,
            Recorrencia = orig.Recorrencia,
            RecorrenciaIntervalo = orig.RecorrenciaIntervalo
        };
        _context.Tarefas.Add(clone);
        await _context.SaveChangesAsync();
        return clone.ToResponse();
    }

    private async Task ClonarRecorrencia(Tarefa concluida)
    {
        var intervalo = concluida.RecorrenciaIntervalo!.Value;
        DateTime? proximoVenc = concluida.DataVencimento;
        if (proximoVenc.HasValue)
        {
            proximoVenc = concluida.Recorrencia switch
            {
                RecorrenciaTipo.Diaria => proximoVenc.Value.AddDays(intervalo),
                RecorrenciaTipo.Semanal => proximoVenc.Value.AddDays(7 * intervalo),
                RecorrenciaTipo.Mensal => proximoVenc.Value.AddMonths(intervalo),
                RecorrenciaTipo.Anual => proximoVenc.Value.AddYears(intervalo),
                RecorrenciaTipo.Custom => proximoVenc.Value.AddDays(intervalo),
                _ => null
            };
        }
        var nova = new Tarefa
        {
            Id = Guid.NewGuid(),
            Titulo = concluida.Titulo,
            Descricao = concluida.Descricao,
            UsuarioId = concluida.UsuarioId,
            DataCriacao = DateTime.UtcNow,
            Status = StatusTarefa.Pendente,
            Concluida = false,
            Prioridade = concluida.Prioridade,
            DataVencimento = proximoVenc,
            CategoriaId = concluida.CategoriaId,
            ProjetoId = concluida.ProjetoId,
            Recorrencia = concluida.Recorrencia,
            RecorrenciaIntervalo = concluida.RecorrenciaIntervalo
        };
        _context.Tarefas.Add(nova);
        await _context.SaveChangesAsync();
    }
}
