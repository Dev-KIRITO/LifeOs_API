namespace ToDoList.Models.DTOs.ItemCompraDto
{
    public class ItemCompraResponseDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Quantidade { get; set; }
        public string? Unidade { get; set; }
        public Guid? CategoriaId { get; set; }
        public string? Categoria { get; set; }
        public bool Comprado { get; set; }
        public Guid UsuarioId { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }
}
