using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models.DTOs.ProjetoDto
{
    public class ProjetoUpdateDto
    {
        [Required, MinLength(1), MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [RegularExpression(@"^#[0-9A-Fa-f]{6}$")]
        public string? Cor { get; set; }
    }
}
