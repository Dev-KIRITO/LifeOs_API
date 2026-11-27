using ToDoList.Models.Enums;

namespace ToDoList.Models.Entities
{
    public class EventoAgenda
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? Local { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public bool IsDiaInteiro { get; set; } = false;

        public string Cor { get; set; } = "#F59E0B";
        public StatusEvento Status { get; set; } = StatusEvento.Agendado;
        public int? LembreteMinutosAntes { get; set; }

        public bool Recorrente { get; set; } = false;
        public RecorrenciaTipo? Recorrencia { get; set; }
        public int? RecorrenciaIntervalo { get; set; }

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
    }
}
