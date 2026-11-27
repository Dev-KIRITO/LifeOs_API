using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models.DTOs.HabitoDto;
using ToDoList.Models.Entities;
using ToDoList.Models.Enums;

namespace ToDoList.Services;

public class HabitoService
{
    private readonly AppDbContext _context;
    public HabitoService(AppDbContext context) => _context = context;

    public async Task<List<HabitoResponseDto>> ListarAsync(Guid usuarioId) =>
        await _context.Habitos.Where(h => h.UsuarioId == usuarioId).OrderByDescending(h => h.CriadoEm).Select(h => h.ToResponse()).ToListAsync();

    public async Task<HabitoResponseDto?> BuscarPorIdAsync(Guid id, Guid usuarioId) =>
        (await _context.Habitos.FirstOrDefaultAsync(h => h.Id == id && h.UsuarioId == usuarioId))?.ToResponse();

    public async Task<(HabitoResponseDto? dto, string? erro)> CriarAsync(HabitoCreateDto dto, Guid usuarioId)
    {
        var nomeNorm = dto.Nome.Trim().ToLower();
        if (await _context.Habitos.AnyAsync(h => h.UsuarioId == usuarioId && h.Nome.ToLower() == nomeNorm && h.ArquivadoEm == null))
            return (null, "Já existe hábito com esse nome.");
        if (dto.Frequencia == FrequenciaHabito.DiasEspecificos && (dto.DiasSemana == null || dto.DiasSemana.Count == 0))
            return (null, "DiasSemana é obrigatório quando Frequencia é DiasEspecificos.");
        if (dto.Frequencia != FrequenciaHabito.DiasEspecificos && dto.DiasSemana != null && dto.DiasSemana.Count > 0)
            return (null, "DiasSemana só deve ser informado para DiasEspecificos.");
        if (dto.Frequencia == FrequenciaHabito.Semanal && dto.MetaSemanal.HasValue && (dto.MetaSemanal < 1 || dto.MetaSemanal > 7))
            return (null, "MetaSemanal deve ser entre 1 e 7.");

        var entity = dto.ToEntity(usuarioId);
        _context.Habitos.Add(entity);
        await _context.SaveChangesAsync();
        return (entity.ToResponse(), null);
    }

    public async Task<(HabitoResponseDto? dto, string? erro)> AtualizarAsync(Guid id, HabitoUpdateDto dto, Guid usuarioId)
    {
        var h = await _context.Habitos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (h is null) return (null, null);
        var nomeNorm = dto.Nome.Trim().ToLower();
        if (await _context.Habitos.AnyAsync(x => x.UsuarioId == usuarioId && x.Id != id && x.Nome.ToLower() == nomeNorm && x.ArquivadoEm == null))
            return (null, "Já existe hábito com esse nome.");
        if (dto.Frequencia == FrequenciaHabito.DiasEspecificos && (dto.DiasSemana == null || dto.DiasSemana.Count == 0))
            return (null, "DiasSemana é obrigatório quando Frequencia é DiasEspecificos.");

        h.Nome = dto.Nome.Trim();
        h.Descricao = dto.Descricao?.Trim();
        h.Cor = dto.Cor ?? h.Cor;
        h.Icone = dto.Icone?.Trim();
        h.Frequencia = dto.Frequencia;
        h.DiasSemanaBitmask = HabitoMapper.ListToBitmask(dto.DiasSemana);
        if (dto.MetaSemanal.HasValue) h.MetaSemanal = dto.MetaSemanal.Value;
        h.Ativo = dto.Ativo;
        await _context.SaveChangesAsync();
        await RecalcularStreak(h.Id);
        return ((await _context.Habitos.FindAsync(id))!.ToResponse(), null);
    }

    public async Task<bool> DeletarAsync(Guid id, Guid usuarioId)
    {
        var h = await _context.Habitos.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId);
        if (h is null) return false;
        _context.Habitos.Remove(h);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(HabitoRegistroResponseDto? dto, string? erro)> CheckinAsync(Guid habitoId, Guid usuarioId, HabitoCheckinDto dto)
    {
        var habito = await _context.Habitos.FirstOrDefaultAsync(h => h.Id == habitoId && h.UsuarioId == usuarioId);
        if (habito is null) return (null, "NOT_FOUND");
        if (!habito.Ativo || habito.ArquivadoEm != null) return (null, "Hábito inativo ou arquivado.");
        if (dto.Data > DateOnly.FromDateTime(DateTime.UtcNow)) return (null, "Data não pode ser futura.");

        var existente = await _context.HabitoRegistros.FirstOrDefaultAsync(r => r.HabitoId == habitoId && r.Data == dto.Data);
        if (existente != null)
        {
            existente.Concluido = dto.Concluido;
            existente.Observacao = dto.Observacao?.Trim();
        }
        else
        {
            var reg = new HabitoRegistro
            {
                Id = Guid.NewGuid(),
                HabitoId = habitoId,
                Data = dto.Data,
                Concluido = dto.Concluido,
                Observacao = dto.Observacao?.Trim(),
                CriadoEm = DateTime.UtcNow
            };
            _context.HabitoRegistros.Add(reg);
        }
        await _context.SaveChangesAsync();
        await RecalcularStreak(habitoId);
        var result = await _context.HabitoRegistros.FirstAsync(r => r.HabitoId == habitoId && r.Data == dto.Data);
        return (result.ToResponse(), null);
    }

    public async Task<bool?> RemoverCheckinAsync(Guid habitoId, DateOnly data, Guid usuarioId)
    {
        var habito = await _context.Habitos.FirstOrDefaultAsync(h => h.Id == habitoId && h.UsuarioId == usuarioId);
        if (habito is null) return null;
        var reg = await _context.HabitoRegistros.FirstOrDefaultAsync(r => r.HabitoId == habitoId && r.Data == data);
        if (reg is null) return null;
        _context.HabitoRegistros.Remove(reg);
        await _context.SaveChangesAsync();
        await RecalcularStreak(habitoId);
        return true;
    }

    public async Task<List<HabitoRegistroResponseDto>> ListarRegistrosAsync(Guid habitoId, Guid usuarioId, DateOnly? de = null, DateOnly? ate = null)
    {
        var habito = await _context.Habitos.FirstOrDefaultAsync(h => h.Id == habitoId && h.UsuarioId == usuarioId);
        if (habito is null) return [];
        var q = _context.HabitoRegistros.Where(r => r.HabitoId == habitoId);
        if (de.HasValue) q = q.Where(r => r.Data >= de.Value);
        if (ate.HasValue) q = q.Where(r => r.Data <= ate.Value);
        return await q.OrderByDescending(r => r.Data).Select(r => r.ToResponse()).ToListAsync();
    }

    public async Task<HabitoStreakDto?> ObterStreakAsync(Guid habitoId, Guid usuarioId)
    {
        var h = await _context.Habitos.FirstOrDefaultAsync(x => x.Id == habitoId && x.UsuarioId == usuarioId);
        if (h is null) return null;
        var total = await _context.HabitoRegistros.CountAsync(r => r.HabitoId == habitoId && r.Concluido);
        return new HabitoStreakDto { StreakAtual = h.StreakAtual, MaiorStreak = h.MaiorStreak, TotalConcluidos = total };
    }

    private async Task RecalcularStreak(Guid habitoId)
    {
        var habito = await _context.Habitos.Include(h => h.Registros).FirstOrDefaultAsync(h => h.Id == habitoId);
        if (habito == null) return;

        var registros = habito.Registros.Where(r => r.Concluido).Select(r => r.Data).OrderBy(d => d).ToList();
        if (registros.Count == 0)
        {
            habito.StreakAtual = 0;
            await _context.SaveChangesAsync();
            return;
        }

        int streakAtual = 0, maiorStreak = habito.MaiorStreak;
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);

        if (habito.Frequencia == FrequenciaHabito.Diaria)
        {
            // conta dias consecutivos terminando em hoje ou ontem
            var set = registros.ToHashSet();
            var cursor = hoje;
            // se hoje não tem registro, começa de ontem
            if (!set.Contains(cursor)) cursor = cursor.AddDays(-1);
            while (set.Contains(cursor))
            {
                streakAtual++;
                cursor = cursor.AddDays(-1);
            }
            // maior streak: varre todo histórico
            int cur = 1, max = 1;
            for (int i = 1; i < registros.Count; i++)
            {
                if (registros[i] == registros[i - 1].AddDays(1)) cur++;
                else cur = 1;
                if (cur > max) max = cur;
            }
            maiorStreak = Math.Max(maiorStreak, max);
        }
        else if (habito.Frequencia == FrequenciaHabito.DiasEspecificos)
        {
            var mask = habito.DiasSemanaBitmask ?? 0;
            bool IsEsperado(DateOnly d) => (mask & (1 << (int)d.DayOfWeek)) != 0;
            var set = registros.ToHashSet();
            var cursor = hoje;
            // avançar para próximo dia esperado se hoje não for esperado
            int guard = 0;
            while (!IsEsperado(cursor) && guard++ < 7) cursor = cursor.AddDays(-1);
            if (!IsEsperado(cursor)) { streakAtual = 0; }
            else
            {
                while (guard++ < 500)
                {
                    if (!IsEsperado(cursor)) { cursor = cursor.AddDays(-1); continue; }
                    if (set.Contains(cursor)) { streakAtual++; cursor = cursor.AddDays(-1); }
                    else break;
                }
            }
            // maior streak aproximado: conta sequências de dias esperados consecutivos com registro
            int cur = 0, max = 0;
            // varre desde o primeiro registro até hoje
            var start = registros.First();
            for (var d = start; d <= hoje; d = d.AddDays(1))
            {
                if (!IsEsperado(d)) continue;
                if (set.Contains(d)) { cur++; if (cur > max) max = cur; }
                else cur = 0;
            }
            maiorStreak = Math.Max(maiorStreak, max);
        }
        else // Semanal
        {
            // agrupa por semana (segunda como início)
            var porSemana = registros.GroupBy(d => InicioSemana(d)).ToDictionary(g => g.Key, g => g.Count());
            var setSemanas = porSemana.Where(kv => kv.Value >= habito.MetaSemanal).Select(kv => kv.Key).ToHashSet();
            var cursorSemana = InicioSemana(hoje);
            if (!setSemanas.Contains(cursorSemana)) cursorSemana = cursorSemana.AddDays(-7);
            while (setSemanas.Contains(cursorSemana))
            {
                streakAtual++;
                cursorSemana = cursorSemana.AddDays(-7);
            }
            int cur = 0, max = 0;
            var minSemana = porSemana.Keys.Min();
            for (var s = minSemana; s <= InicioSemana(hoje); s = s.AddDays(7))
            {
                if (setSemanas.Contains(s)) { cur++; if (cur > max) max = cur; }
                else cur = 0;
            }
            maiorStreak = Math.Max(maiorStreak, max);
        }

        habito.StreakAtual = streakAtual;
        habito.MaiorStreak = Math.Max(habito.MaiorStreak, maiorStreak);
        await _context.SaveChangesAsync();
    }

    private static DateOnly InicioSemana(DateOnly d)
    {
        int diff = d.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)d.DayOfWeek - 1; // segunda=0
        return d.AddDays(-diff);
    }
}
