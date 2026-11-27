using ToDoList.Models.Enums;

namespace ToDoList.Models.DTOs.HabitoDto
{
    public class HabitoResponseDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string Cor { get; set; } = "#06B6D4";
        public string? Icone { get; set; }
        public FrequenciaHabito Frequencia { get; set; }
        public List<int>? DiasSemana { get; set; }
        public int MetaSemanal { get; set; }
        public bool Ativo { get; set; }
        public int StreakAtual { get; set; }
        public int MaiorStreak { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? ArquivadoEm { get; set; }
        public Guid UsuarioId { get; set; }
    }

    public class HabitoRegistroResponseDto
    {
        public Guid Id { get; set; }
        public Guid HabitoId { get; set; }
        public DateOnly Data { get; set; }
        public bool Concluido { get; set; }
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    public class HabitoCheckinDto
    {
        public DateOnly Data { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public bool Concluido { get; set; } = true;
        public string? Observacao { get; set; }
    }

    public class HabitoStreakDto
    {
        public int StreakAtual { get; set; }
        public int MaiorStreak { get; set; }
        public int TotalConcluidos { get; set; }
    }
}
