using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.EventoDto
{
    public class EventoResponseDto
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? Local { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public bool IsDiaInteiro { get; set; }
        public string Cor { get; set; } = "#F59E0B";
        public StatusEvento Status { get; set; }
        public int? LembreteMinutosAntes { get; set; }
        public bool Recorrente { get; set; }
        public RecorrenciaTipo? Recorrencia { get; set; }
        public int? RecorrenciaIntervalo { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
        public Guid UsuarioId { get; set; }
    }
}
