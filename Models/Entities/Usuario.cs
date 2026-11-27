namespace ToDoList.Models.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // Todo usuário é administrador da própria conta por padrão
        public string Role { get; set; } = "Administrador";
        public string Perfil { get; set; } = "Administrador";

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
        public ICollection<Comentario>? Comentarios { get; set; }
        public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
        public ICollection<Projeto> Projetos { get; set; } = new List<Projeto>();
        public ICollection<Habito> Habitos { get; set; } = new List<Habito>();
        public ICollection<EventoAgenda> Eventos { get; set; } = new List<EventoAgenda>();
        public ICollection<ItemCompra> ItemCompras { get; set; } = new List<ItemCompra>();
    }
}
