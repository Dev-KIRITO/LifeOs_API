namespace ToDoList.Models.DTOs.UsuarioDto
{
    public class UsuarioResponseDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "Administrador";
        public string Perfil { get; set; } = "Administrador";
        // public List<TarefaResponseDto> Tarefas { get; set; } = [];
    }
}
