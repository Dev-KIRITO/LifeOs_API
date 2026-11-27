namespace ToDoList.Models.Entities
{
    public class HabitoRegistro
    {
        public Guid Id { get; set; }
        public Guid HabitoId { get; set; }
        public Habito? Habito { get; set; }
        public DateOnly Data { get; set; }
        public bool Concluido { get; set; } = true;
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
