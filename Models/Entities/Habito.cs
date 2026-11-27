using ToDoList.Models.Enums;

namespace ToDoList.Models.Entities
{
    public class Habito
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string Cor { get; set; } = "#06B6D4";
        public string? Icone { get; set; }

        public FrequenciaHabito Frequencia { get; set; } = FrequenciaHabito.Diaria;
        public int? DiasSemanaBitmask { get; set; }
        public int MetaSemanal { get; set; } = 1;

        public bool Ativo { get; set; } = true;
        public int StreakAtual { get; set; } = 0;
        public int MaiorStreak { get; set; } = 0;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? ArquivadoEm { get; set; }

        public ICollection<HabitoRegistro> Registros { get; set; } = new List<HabitoRegistro>();
    }
}
