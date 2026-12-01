using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.ItemCompraDto;
using ToDoList.Models.Entities;

namespace ToDoList.Services;

public class ItemCompraService
{
    private readonly AppDbContext _context;
    public ItemCompraService(AppDbContext context) => _context = context;

    public async Task<List<ItemCompraResponseDto>> ListarAsync(Guid usuarioId)
    {
        var itens = await _context.ItemCompras
            .Include(i => i.Categoria)
            .Where(i => i.UsuarioId == usuarioId)
            .OrderByDescending(i => i.DataCriacao)
            .ToListAsync();

        return itens.Select(i => i.ToResponse()).ToList();
    }

    // Retorna null se não existe, e forbidden=true se pertence a outro usuário
    public async Task<(ItemCompraResponseDto? dto, bool forbidden)> BuscarPorIdAsync(Guid id, Guid usuarioId)
    {
        var item = await _context.ItemCompras
            .Include(i => i.Categoria)
            .FirstOrDefaultAsync(i => i.Id == id);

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

        var (categoriaId, categoria, erro) = await ResolverCategoriaAsync(dto.CategoriaId, dto.Categoria, usuarioId);
        if (erro != null) return (null, erro);

        var entity = dto.ToEntity(usuarioId);
        entity.CategoriaId = categoriaId;
        entity.Categoria = categoria;

        _context.ItemCompras.Add(entity);
        await _context.SaveChangesAsync();
        return (entity.ToResponse(), null);
    }

    public async Task<(ItemCompraResponseDto? dto, string? erro, bool forbidden)> AtualizarAsync(Guid id, ItemCompraUpdateDto dto, Guid usuarioId)
    {
        var item = await _context.ItemCompras
            .Include(i => i.Categoria)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null) return (null, null, false);
        if (item.UsuarioId != usuarioId) return (null, null, true);

        if (string.IsNullOrWhiteSpace(dto.Nome))
            return (null, "Nome é obrigatório.", false);
        if (dto.Quantidade < 0)
            return (null, "Quantidade não pode ser negativa.", false);
        if (dto.Quantidade > 99999)
            return (null, "Quantidade máxima é 99999.", false);

        var (categoriaId, categoria, erro) = await ResolverCategoriaAsync(dto.CategoriaId, dto.Categoria, usuarioId);
        if (erro != null) return (null, erro, false);

        item.Nome = dto.Nome.Trim();
        item.Quantidade = dto.Quantidade;
        item.Unidade = dto.Unidade?.Trim();
        item.CategoriaId = categoriaId;
        item.Categoria = categoria;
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
        var item = await _context.ItemCompras
            .Include(i => i.Categoria)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null) return (null, false, true);
        if (item.UsuarioId != usuarioId) return (null, true, false);
        item.Comprado = comprado;
        item.DataAtualizacao = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return (item.ToResponse(), false, false);
    }

    private async Task<(Guid? id, Categoria? categoria, string? erro)> ResolverCategoriaAsync(Guid? categoriaId, string? categoriaNome, Guid usuarioId)
    {
        if (categoriaId.HasValue)
        {
            var cat = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == categoriaId.Value && c.UsuarioId == usuarioId);
            if (cat is null) return (null, null, "Categoria não encontrada.");
            return (cat.Id, cat, null);
        }

        if (string.IsNullOrWhiteSpace(categoriaNome))
            return (null, null, null);

        var nome = categoriaNome.Trim();
        var nomeNorm = nome.ToLower();

        var existente = await _context.Categorias
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Nome.ToLower() == nomeNorm);
        if (existente is not null) return (existente.Id, existente, null);

        if (await _context.Categorias.CountAsync(c => c.UsuarioId == usuarioId) >= 20)
            return (null, null, "Limite de 20 categorias atingido.");

        var nova = new Categoria
        {
            Id = Guid.NewGuid(),
            Nome = nome,
            UsuarioId = usuarioId,
            CriadoEm = DateTime.UtcNow
        };
        _context.Categorias.Add(nova);
        return (nova.Id, nova, null);
    }
}
