using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models.DTOs.ItemCompraDto
{
    public class ItemCompraCreateDto
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(1, ErrorMessage = "Nome não pode ser vazio")]
        [MaxLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantidade é obrigatória")]
        [Range(0, 99999, ErrorMessage = "Quantidade deve estar entre 0 e 99999")]
        public decimal Quantidade { get; set; } = 1;

        [MaxLength(20, ErrorMessage = "Unidade deve ter no máximo 20 caracteres")]
        public string? Unidade { get; set; }

        public Guid? CategoriaId { get; set; }

        [MaxLength(50, ErrorMessage = "Categoria deve ter no máximo 50 caracteres")]
        public string? Categoria { get; set; }

        public bool Comprado { get; set; } = false;
    }
}
