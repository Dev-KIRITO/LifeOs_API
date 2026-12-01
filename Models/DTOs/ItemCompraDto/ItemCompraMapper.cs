using ToDoList.Models.Entities;

namespace ToDoList.Models.DTOs.ItemCompraDto
{
    public static class ItemCompraMapper
    {
        public static ItemCompraResponseDto ToResponse(this ItemCompra e) => new()
        {
            Id = e.Id,
            Nome = e.Nome,
            Quantidade = e.Quantidade,
            Unidade = e.Unidade,
            CategoriaId = e.CategoriaId,
            Categoria = e.Categoria?.Nome,
            Comprado = e.Comprado,
            UsuarioId = e.UsuarioId,
            DataCriacao = e.DataCriacao,
            DataAtualizacao = e.DataAtualizacao
        };

        public static ItemCompra ToEntity(this ItemCompraCreateDto dto, Guid usuarioId) => new()
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome.Trim(),
            Quantidade = dto.Quantidade,
            Unidade = dto.Unidade?.Trim(),
            CategoriaId = dto.CategoriaId,
            Comprado = dto.Comprado,
            UsuarioId = usuarioId,
            DataCriacao = DateTime.UtcNow,
            DataAtualizacao = DateTime.UtcNow
        };
    }

    public class ItemCompraCompradoDto
    {
        public bool Comprado { get; set; }
    }
}
