namespace ToDoList.Models.Entities
{
    public class Projeto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string Cor { get; set; } = "#6366F1";
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? ArquivadoEm { get; set; }
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
    }
}
