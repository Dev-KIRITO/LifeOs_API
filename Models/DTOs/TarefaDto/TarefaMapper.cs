using ToDoList.Models.Entities;
using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.TarefaDto;

public static class TarefaMapper
{
    public static TarefaResponseDto ToResponse(this Tarefa t) => new()
    {
        Id = t.Id,
        Titulo = t.Titulo,
        Descricao = t.Descricao,
        Concluida = t.Concluida,
        Status = t.Status,
        Prioridade = t.Prioridade,
        DataCriacao = t.DataCriacao,
        AtualizadaEm = t.AtualizadaEm,
        DataVencimento = t.DataVencimento,
        DataConclusao = t.DataConclusao,
        Recorrencia = t.Recorrencia,
        RecorrenciaIntervalo = t.RecorrenciaIntervalo,
        CategoriaId = t.CategoriaId,
        ProjetoId = t.ProjetoId,
        UsuarioId = t.UsuarioId
    };

    public static Tarefa ToEntity(this TarefaCreateDto dto, Guid usuarioId)
    {
        var status = dto.Status ?? StatusTarefa.Pendente;
        var concluida = status == StatusTarefa.Concluida;
        return new()
        {
            Id = Guid.NewGuid(),
            Titulo = dto.Titulo.Trim(),
            Descricao = dto.Descricao?.Trim(),
            UsuarioId = usuarioId,
            DataCriacao = DateTime.UtcNow,
            AtualizadaEm = DateTime.UtcNow,
            Status = status,
            Concluida = concluida,
            Prioridade = dto.Prioridade ?? PrioridadeTarefa.Media,
            DataVencimento = dto.DataVencimento,
            DataConclusao = concluida ? DateTime.UtcNow : null,
            CategoriaId = dto.CategoriaId,
            ProjetoId = dto.ProjetoId,
            Recorrencia = dto.Recorrencia ?? RecorrenciaTipo.Nenhuma,
            RecorrenciaIntervalo = dto.RecorrenciaIntervalo
        };
    }
}