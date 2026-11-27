namespace ToDoList.Models.DTOs.ProjetoDto
{
    public class ProjetoResponseDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string Cor { get; set; } = "#6366F1";
        public DateTime CriadoEm { get; set; }
        public DateTime? ArquivadoEm { get; set; }
        public Guid UsuarioId { get; set; }
        public int TotalTarefas { get; set; }
    }
}
