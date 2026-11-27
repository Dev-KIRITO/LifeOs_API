namespace ToDoList.Models.Entities
{
    public class Categoria
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cor { get; set; } = "#6366F1";
        public string? Icone { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
        public ICollection<ItemCompra> ItemCompras { get; set; } = new List<ItemCompra>();
    }
}
