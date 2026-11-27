namespace ToDoList.Models.Entities
{
    public class ItemCompra
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Quantidade { get; set; } = 1;
        public string? Unidade { get; set; }
        public Guid? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        public bool Comprado { get; set; } = false;
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
    }
}
