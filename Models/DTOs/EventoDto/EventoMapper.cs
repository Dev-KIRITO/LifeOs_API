using ToDoList.Models.Entities;

namespace ToDoList.Models.DTOs.EventoDto
{
    public static class EventoMapper
    {
        public static EventoResponseDto ToResponse(this EventoAgenda e) => new()
        {
            Id = e.Id,
            Titulo = e.Titulo,
            Descricao = e.Descricao,
            Local = e.Local,
            DataInicio = e.DataInicio,
            DataFim = e.DataFim,
            IsDiaInteiro = e.IsDiaInteiro,
            Cor = e.Cor,
            Status = e.Status,
            LembreteMinutosAntes = e.LembreteMinutosAntes,
            Recorrente = e.Recorrente,
            Recorrencia = e.Recorrencia,
            RecorrenciaIntervalo = e.RecorrenciaIntervalo,
            CriadoEm = e.CriadoEm,
            AtualizadoEm = e.AtualizadoEm,
            UsuarioId = e.UsuarioId
        };

        public static EventoAgenda ToEntity(this EventoCreateDto dto, Guid usuarioId) => new()
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Titulo = dto.Titulo.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Local = dto.Local?.Trim(),
            DataInicio = dto.DataInicio.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(dto.DataInicio, DateTimeKind.Utc) : dto.DataInicio.ToUniversalTime(),
            DataFim = dto.DataFim.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(dto.DataFim, DateTimeKind.Utc) : dto.DataFim.ToUniversalTime(),
            IsDiaInteiro = dto.IsDiaInteiro,
            Cor = dto.Cor ?? "#F59E0B",
            LembreteMinutosAntes = dto.LembreteMinutosAntes,
            Recorrente = dto.Recorrente,
            Recorrencia = dto.Recorrencia,
            RecorrenciaIntervalo = dto.RecorrenciaIntervalo,
            CriadoEm = DateTime.UtcNow
        };
    }
}
