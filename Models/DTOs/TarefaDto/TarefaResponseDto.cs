using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.TarefaDto
{
    public class TarefaResponseDto
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public bool Concluida { get; set; }
        public StatusTarefa Status { get; set; }
        public PrioridadeTarefa Prioridade { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? AtualizadaEm { get; set; }
        public DateTime? DataVencimento { get; set; }
        public DateTime? DataConclusao { get; set; }
        public RecorrenciaTipo Recorrencia { get; set; }
        public int? RecorrenciaIntervalo { get; set; }
        public Guid? CategoriaId { get; set; }
        public Guid? ProjetoId { get; set; }
        public Guid UsuarioId { get; set; }
    }
}
