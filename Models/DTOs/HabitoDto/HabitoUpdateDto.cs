using System.ComponentModel.DataAnnotations;
using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.HabitoDto
{
    public class HabitoUpdateDto
    {
        [Required, MinLength(1), MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [RegularExpression(@"^#[0-9A-Fa-f]{6}$")]
        public string? Cor { get; set; }

        [MaxLength(50)]
        public string? Icone { get; set; }

        public FrequenciaHabito Frequencia { get; set; }
        public List<int>? DiasSemana { get; set; }

        [Range(1, 7)]
        public int? MetaSemanal { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
