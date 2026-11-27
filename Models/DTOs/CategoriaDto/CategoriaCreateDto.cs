using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models.DTOs.CategoriaDto
{
    public class CategoriaCreateDto
    {
        [Required, MinLength(1), MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Cor deve ser hex #RRGGBB")]
        public string? Cor { get; set; }

        [MaxLength(50)]
        public string? Icone { get; set; }
    }
}
