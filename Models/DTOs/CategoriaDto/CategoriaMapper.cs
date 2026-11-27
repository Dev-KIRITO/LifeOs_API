using ToDoList.Models.Entities;

namespace ToDoList.Models.DTOs.CategoriaDto
{
    public static class CategoriaMapper
    {
        public static CategoriaResponseDto ToResponse(this Categoria c) => new()
        {
            Id = c.Id,
            Nome = c.Nome,
            Cor = c.Cor,
            Icone = c.Icone,
            CriadoEm = c.CriadoEm,
            UsuarioId = c.UsuarioId
        };

        public static Categoria ToEntity(this CategoriaCreateDto dto, Guid usuarioId) => new()
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome.Trim(),
            Cor = dto.Cor ?? "#6366F1",
            Icone = dto.Icone?.Trim(),
            UsuarioId = usuarioId,
            CriadoEm = DateTime.UtcNow
        };
    }
}
