using ToDoList.Models.Enums;

namespace ToDoList.Models.Entities
{
    public class Tarefa
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; } = string.Empty;

        // Legado — mantido para compatibilidade com ToDoListFront
        public bool Concluida { get; set; } = false;

        public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
        public PrioridadeTarefa Prioridade { get; set; } = PrioridadeTarefa.Media;

        // DateTime.UtcNow: Pega o horário exato que foi enviado
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadaEm { get; set; } = DateTime.UtcNow;
        public DateTime? DataVencimento { get; set; }
        public DateTime? DataConclusao { get; set; }

        public RecorrenciaTipo Recorrencia { get; set; } = RecorrenciaTipo.Nenhuma;
        public int? RecorrenciaIntervalo { get; set; }

        // Relação com o Usuário 1 para N
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public Guid? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public Guid? ProjetoId { get; set; }
        public Projeto? Projeto { get; set; }

        public ICollection<Comentario>? Comentarios { get; set; }
    }
}
