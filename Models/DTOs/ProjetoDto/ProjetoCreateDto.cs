using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models.DTOs.ProjetoDto
{
    public class ProjetoCreateDto
    {
        [Required, MinLength(1), MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Cor deve ser hex #RRGGBB")]
        public string? Cor { get; set; }
    }
}
