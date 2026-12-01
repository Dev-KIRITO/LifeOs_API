using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models.DTOs.Auth
{
    public class TrocarSenhaDto
    {
        [Required(ErrorMessage = "A senha atual é obrigatória!")]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required(ErrorMessage = "A nova senha é obrigatória!")]
        [MinLength(6, ErrorMessage = "A nova senha deve ter pelo menos 6 caracteres!")]
        [MaxLength(16, ErrorMessage = "A nova senha deve ter no máximo 16 caracteres!")]
        public string NovaSenha { get; set; } = string.Empty;
    }
}
