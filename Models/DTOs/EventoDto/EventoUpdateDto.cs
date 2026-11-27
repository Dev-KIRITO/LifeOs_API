using System.ComponentModel.DataAnnotations;
using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.EventoDto
{
    public class EventoUpdateDto
    {
        [Required, MinLength(1), MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Descricao { get; set; }

        [MaxLength(200)]
        public string? Local { get; set; }

        [Required]
        public DateTime DataInicio { get; set; }

        [Required]
        public DateTime DataFim { get; set; }

        public bool IsDiaInteiro { get; set; }
        public StatusEvento Status { get; set; } = StatusEvento.Agendado;

        [RegularExpression(@"^#[0-9A-Fa-f]{6}$")]
        public string? Cor { get; set; }

        [Range(5, 1440)]
        public int? LembreteMinutosAntes { get; set; }

        public bool Recorrente { get; set; }
        public RecorrenciaTipo? Recorrencia { get; set; }
        public int? RecorrenciaIntervalo { get; set; }
    }
}
