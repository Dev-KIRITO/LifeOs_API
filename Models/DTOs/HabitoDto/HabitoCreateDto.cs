using System.ComponentModel.DataAnnotations;
using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.HabitoDto
{
    public class HabitoCreateDto
    {
        [Required, MinLength(1), MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [RegularExpression(@"^#[0-9A-Fa-f]{6}$")]
        public string? Cor { get; set; }

        [MaxLength(50)]
        public string? Icone { get; set; }

        public FrequenciaHabito Frequencia { get; set; } = FrequenciaHabito.Diaria;

        // Usado quando Frequencia == DiasEspecificos: lista 0=Dom ... 6=Sab ou 1=Seg...7=Dom
        // Aceitamos 0-6 (Dom-Sab) ou 1-7 (Seg-Dom). Validado no Service.
        public List<int>? DiasSemana { get; set; }

        [Range(1, 7)]
        public int? MetaSemanal { get; set; }
    }
}
