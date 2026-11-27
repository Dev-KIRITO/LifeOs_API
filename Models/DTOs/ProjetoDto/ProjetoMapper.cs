using ToDoList.Models.Entities;

namespace ToDoList.Models.DTOs.ProjetoDto
{
    public static class ProjetoMapper
    {
        public static ProjetoResponseDto ToResponse(this Projeto p, int totalTarefas = 0) => new()
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Cor = p.Cor,
            CriadoEm = p.CriadoEm,
            ArquivadoEm = p.ArquivadoEm,
            UsuarioId = p.UsuarioId,
            TotalTarefas = totalTarefas
        };

        public static Projeto ToEntity(this ProjetoCreateDto dto, Guid usuarioId) => new()
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Cor = dto.Cor ?? "#6366F1",
            UsuarioId = usuarioId,
            CriadoEm = DateTime.UtcNow
        };
    }
}
