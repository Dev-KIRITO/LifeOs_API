using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models.DTOs.UsuarioDto
{
    public class UsuarioUpdateDto
    {
        [Required, MinLength(2), MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = string.Empty;
    }
}
