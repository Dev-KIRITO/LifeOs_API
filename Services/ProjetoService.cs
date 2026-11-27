using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.ProjetoDto;

namespace ToDoList.Services;

public class ProjetoService
{
    private readonly AppDbContext _context;
    public ProjetoService(AppDbContext context) => _context = context;

    public async Task<List<ProjetoResponseDto>> ListarAsync(Guid usuarioId)
    {
        return await _context.Projetos.Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.CriadoEm)
            .Select(p => new ProjetoResponseDto
            {
                Id = p.Id, Nome = p.Nome, Descricao = p.Descricao, Cor = p.Cor,
                CriadoEm = p.CriadoEm, ArquivadoEm = p.ArquivadoEm, UsuarioId = p.UsuarioId,
                TotalTarefas = p.Tarefas.Count
            }).ToListAsync();
    }

    public async Task<ProjetoResponseDto?> BuscarPorIdAsync(Guid id, Guid usuarioId)
    {
        var p = await _context.Projetos.Include(x => x.Tarefas).FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        return p == null ? null : p.ToResponse(p.Tarefas.Count);
    }

    public async Task<(ProjetoResponseDto? dto, string? erro)> CriarAsync(ProjetoCreateDto dto, Guid usuarioId)
    {
        var nomeNorm = dto.Nome.Trim().ToLower();
        if (await _context.Projetos.AnyAsync(p => p.UsuarioId == usuarioId && p.Nome.ToLower() == nomeNorm))
            return (null, "Já existe projeto com esse nome.");
        if (await _context.Projetos.CountAsync(p => p.UsuarioId == usuarioId) >= 20)
            return (null, "Limite de 20 projetos atingido.");

        var entity = dto.ToEntity(usuarioId);
        _context.Projetos.Add(entity);
        await _context.SaveChangesAsync();
        return (entity.ToResponse(), null);
    }

    public async Task<(ProjetoResponseDto? dto, string? erro)> AtualizarAsync(Guid id, ProjetoUpdateDto dto, Guid usuarioId)
    {
        var p = await _context.Projetos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (p is null) return (null, null);
        var nomeNorm = dto.Nome.Trim().ToLower();
        if (await _context.Projetos.AnyAsync(x => x.UsuarioId == usuarioId && x.Id != id && x.Nome.ToLower() == nomeNorm))
            return (null, "Já existe projeto com esse nome.");
        p.Nome = dto.Nome.Trim();
        p.Descricao = dto.Descricao?.Trim();
        p.Cor = dto.Cor ?? p.Cor;
        await _context.SaveChangesAsync();
        return (p.ToResponse(), null);
    }

    public async Task<bool> DeletarAsync(Guid id, Guid usuarioId)
    {
        var p = await _context.Projetos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (p is null) return false;
        await _context.Tarefas.Where(t => t.ProjetoId == id).ExecuteUpdateAsync(s => s.SetProperty(t => t.ProjetoId, (Guid?)null));
        _context.Projetos.Remove(p);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<ProjetoResponseDto?> ArquivarAsync(Guid id, Guid usuarioId, bool arquivar)
    {
        var p = await _context.Projetos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (p is null) return null;
        p.ArquivadoEm = arquivar ? DateTime.UtcNow : null;
        await _context.SaveChangesAsync();
        return p.ToResponse();
    }
}
