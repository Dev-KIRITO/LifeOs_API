using System.ComponentModel.DataAnnotations;
using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.TarefaDto
{
    public class TarefaUpdateDto
    {
        [Required, MinLength(1), MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Descricao { get; set; }

        // Legado: mantido para compatibilidade com ToDoListFront
        public bool Concluida { get; set; }

        public PrioridadeTarefa? Prioridade { get; set; }
        public StatusTarefa? Status { get; set; }
        public DateTime? DataVencimento { get; set; }
        public Guid? CategoriaId { get; set; }
        public Guid? ProjetoId { get; set; }
        public RecorrenciaTipo? Recorrencia { get; set; }
        public int? RecorrenciaIntervalo { get; set; }
    }
}
