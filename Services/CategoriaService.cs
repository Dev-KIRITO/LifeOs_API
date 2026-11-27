using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.CategoriaDto;

namespace ToDoList.Services;

public class CategoriaService
{
    private readonly AppDbContext _context;
    public CategoriaService(AppDbContext context) => _context = context;

    public async Task<List<CategoriaResponseDto>> ListarAsync(Guid usuarioId) =>
        await _context.Categorias.Where(c => c.UsuarioId == usuarioId).OrderBy(c => c.Nome).Select(c => c.ToResponse()).ToListAsync();

    public async Task<CategoriaResponseDto?> BuscarPorIdAsync(Guid id, Guid usuarioId) =>
        (await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId))?.ToResponse();

    public async Task<(CategoriaResponseDto? dto, string? erro)> CriarAsync(CategoriaCreateDto dto, Guid usuarioId)
    {
        var nomeNorm = dto.Nome.Trim().ToLower();
        if (await _context.Categorias.AnyAsync(c => c.UsuarioId == usuarioId && c.Nome.ToLower() == nomeNorm))
            return (null, "Já existe categoria com esse nome.");
        if (await _context.Categorias.CountAsync(c => c.UsuarioId == usuarioId) >= 20)
            return (null, "Limite de 20 categorias atingido.");

        var entity = dto.ToEntity(usuarioId);
        _context.Categorias.Add(entity);
        await _context.SaveChangesAsync();
        return (entity.ToResponse(), null);
    }

    public async Task<(CategoriaResponseDto? dto, string? erro)> AtualizarAsync(Guid id, CategoriaUpdateDto dto, Guid usuarioId)
    {
        var cat = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId);
        if (cat is null) return (null, null);
        var nomeNorm = dto.Nome.Trim().ToLower();
        if (await _context.Categorias.AnyAsync(c => c.UsuarioId == usuarioId && c.Id != id && c.Nome.ToLower() == nomeNorm))
            return (null, "Já existe categoria com esse nome.");
        cat.Nome = dto.Nome.Trim();
        cat.Cor = dto.Cor ?? cat.Cor;
        cat.Icone = dto.Icone?.Trim();
        await _context.SaveChangesAsync();
        return (cat.ToResponse(), null);
    }

    public async Task<bool> DeletarAsync(Guid id, Guid usuarioId)
    {
        var cat = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId);
        if (cat is null) return false;
        // NoAction: limpar FKs manualmente antes de deletar (evita cycle/multiple cascade no SQL Server)
        await _context.Tarefas.Where(t => t.CategoriaId == id).ExecuteUpdateAsync(s => s.SetProperty(t => t.CategoriaId, (Guid?)null));
        await _context.ItemCompras.Where(i => i.CategoriaId == id).ExecuteUpdateAsync(s => s.SetProperty(i => i.CategoriaId, (Guid?)null));
        _context.Categorias.Remove(cat);
        await _context.SaveChangesAsync();
        return true;
    }
}
