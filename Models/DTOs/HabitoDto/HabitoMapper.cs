using ToDoList.Models.Entities;

namespace ToDoList.Models.DTOs.HabitoDto
{
    public static class HabitoMapper
    {
        public static HabitoResponseDto ToResponse(this Habito h) => new()
        {
            Id = h.Id,
            Nome = h.Nome,
            Descricao = h.Descricao,
            Cor = h.Cor,
            Icone = h.Icone,
            Frequencia = h.Frequencia,
            DiasSemana = BitmaskToList(h.DiasSemanaBitmask),
            MetaSemanal = h.MetaSemanal,
            Ativo = h.Ativo,
            StreakAtual = h.StreakAtual,
            MaiorStreak = h.MaiorStreak,
            CriadoEm = h.CriadoEm,
            ArquivadoEm = h.ArquivadoEm,
            UsuarioId = h.UsuarioId
        };

        public static Habito ToEntity(this HabitoCreateDto dto, Guid usuarioId) => new()
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Cor = dto.Cor ?? "#06B6D4",
            Icone = dto.Icone?.Trim(),
            Frequencia = dto.Frequencia,
            DiasSemanaBitmask = ListToBitmask(dto.DiasSemana),
            MetaSemanal = dto.MetaSemanal ?? 1,
            CriadoEm = DateTime.UtcNow
        };

        public static HabitoRegistroResponseDto ToResponse(this HabitoRegistro r) => new()
        {
            Id = r.Id,
            HabitoId = r.HabitoId,
            Data = r.Data,
            Concluido = r.Concluido,
            Observacao = r.Observacao,
            CriadoEm = r.CriadoEm
        };

        public static int? ListToBitmask(List<int>? dias)
        {
            if (dias == null || dias.Count == 0) return null;
            int mask = 0;
            foreach (var d in dias)
            {
                int normalized = d switch
                {
                    7 => 0, // Dom como 7 -> 0
                    _ => d
                };
                if (normalized >= 0 && normalized <= 6)
                    mask |= 1 << normalized;
            }
            return mask == 0 ? null : mask;
        }

        public static List<int>? BitmaskToList(int? mask)
        {
            if (mask == null) return null;
            var list = new List<int>();
            for (int i = 0; i < 7; i++)
                if ((mask.Value & (1 << i)) != 0) list.Add(i);
            return list.Count == 0 ? null : list;
        }
    }
}
