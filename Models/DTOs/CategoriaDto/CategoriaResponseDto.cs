namespace ToDoList.Models.DTOs.CategoriaDto
{
    public class CategoriaResponseDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cor { get; set; } = "#6366F1";
        public string? Icone { get; set; }
        public DateTime CriadoEm { get; set; }
        public Guid UsuarioId { get; set; }
    }
}
