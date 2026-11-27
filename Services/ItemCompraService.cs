using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.ItemCompraDto;

namespace ToDoList.Services;

public class ItemCompraService
{
    private readonly AppDbContext _context;
    public ItemCompraService(AppDbContext context) => _context = context;

    public async Task<List<ItemCompraResponseDto>> ListarAsync(Guid usuarioId) =>
        await _context.ItemCompras
            .Where(i => i.UsuarioId == usuarioId)
            .OrderByDescending(i => i.DataCriacao)
            .Select(i => i.ToResponse())
            .ToListAsync();

    // Retorna null se não existe, e forbidden=true se pertence a outro usuário
    public async Task<(ItemCompraResponseDto? dto, bool forbidden)> BuscarPorIdAsync(Guid id, Guid usuarioId)
    {
        var item = await _context.ItemCompras.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null) return (null, false);
        if (item.UsuarioId != usuarioId) return (null, true);
        return (item.ToResponse(), false);
    }

    public async Task<(ItemCompraResponseDto? dto, string? erro)> CriarAsync(ItemCompraCreateDto dto, Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            return (null, "Nome é obrigatório.");

        if (dto.Quantidade < 0)
            return (null, "Quantidade não pode ser negativa.");

        if (dto.Quantidade > 99999)
            return (null, "Quantidade máxima é 99999.");

        if (dto.CategoriaId.HasValue)
        {
            var catOk = await _context.Categorias.AnyAsync(c => c.Id == dto.CategoriaId.Value && c.UsuarioId == usuarioId);
            if (!catOk) return (null, "Categoria não encontrada.");
        }

        var entity = dto.ToEntity(usuarioId);
        _context.ItemCompras.Add(entity);
        await _context.SaveChangesAsync();
        return (entity.ToResponse(), null);
    }

    public async Task<(ItemCompraResponseDto? dto, string? erro, bool forbidden)> AtualizarAsync(Guid id, ItemCompraUpdateDto dto, Guid usuarioId)
    {
        var item = await _context.ItemCompras.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null) return (null, null, false);
        if (item.UsuarioId != usuarioId) return (null, null, true);

        if (string.IsNullOrWhiteSpace(dto.Nome))
            return (null, "Nome é obrigatório.", false);
        if (dto.Quantidade < 0)
            return (null, "Quantidade não pode ser negativa.", false);
        if (dto.Quantidade > 99999)
            return (null, "Quantidade máxima é 99999.", false);

        if (dto.CategoriaId.HasValue)
        {
            var catOk = await _context.Categorias.AnyAsync(c => c.Id == dto.CategoriaId.Value && c.UsuarioId == usuarioId);
            if (!catOk) return (null, "Categoria não encontrada.", false);
        }

        item.Nome = dto.Nome.Trim();
        item.Quantidade = dto.Quantidade;
        item.Unidade = dto.Unidade?.Trim();
        item.CategoriaId = dto.CategoriaId;
        item.Comprado = dto.Comprado;
        item.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (item.ToResponse(), null, false);
    }

    public async Task<(bool sucesso, bool forbidden)> DeletarAsync(Guid id, Guid usuarioId)
    {
        var item = await _context.ItemCompras.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null) return (false, false);
        if (item.UsuarioId != usuarioId) return (false, true);
        _context.ItemCompras.Remove(item);
        await _context.SaveChangesAsync();
        return (true, false);
    }

    public async Task<(ItemCompraResponseDto? dto, bool forbidden, bool notFound)> AtualizarCompradoAsync(Guid id, bool comprado, Guid usuarioId)
    {
        var item = await _context.ItemCompras.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null) return (null, false, true);
        if (item.UsuarioId != usuarioId) return (null, true, false);
        item.Comprado = comprado;
        item.DataAtualizacao = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return (item.ToResponse(), false, false);
    }
}
