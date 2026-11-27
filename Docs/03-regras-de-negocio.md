# 03 — Regras de Negócio

## 1. Autenticação & Autorização
- JWT expira em 1h (`AuthService.GerarToken` já faz).
- Todo endpoint exceto `register/login` exige `ClaimTypes.NameIdentifier`; serviços filtram por `usuarioId`.
- `Forbid()` (403) quando recurso pertence a outro usuário; `NotFound` quando não existe.
- Email único case-insensitive (`ToLower()` no create); senha min 6 max 16, hash BCrypt.
- Nunca retornar `PasswordHash` em DTOs.

## 2. Tarefas
- **Título obrigatório**, trim, max 200; descrição max 1000.
- **Anti-duplicidade**: não permitir duas tarefas com mesmo `titulo` (trim + ToLower) para mesmo `usuarioId` com `status != Cancelada` nos últimos 30 dias. Retorna `409 Conflict`.
- **Compatibilidade**: `Concluida` (legado bool) é derivado de `Status == Concluida`. Ao atualizar via DTO legado `{concluida: true}`, setar `Status=Concluida` e `DataConclusao=UtcNow`; e vice-versa.
- **Status flow**: `Pendente -> EmAndamento -> Concluida`; `Cancelada` pode vir de qualquer; `Adiada` volta para `Pendente` com novo `DataVencimento`.
- **Prioridade**: default `Media`; aceita 0-3, valida enum.
- **Datas**: `DataVencimento` se informada deve ser >= hoje (ou >= DataCriacao); `DataConclusao` só preenchida quando `Status=Concluida`, limpa se reabrir.
- **Recorrência**: se `Recorrencia != Nenhuma`, `RecorrenciaIntervalo` é obrigatório (>=1). Ao concluir tarefa recorrente, **clonar** próxima ocorrência com `DataVencimento + intervalo`.
- **Categoria/Projeto**: se informados, devem pertencer ao mesmo `usuarioId`, senão `400`.
- Filtros no `ListarAsync`: combinar `status`, `prioridade`, `categoriaId`, `projetoId`, `vencimentoAte`, `concluida`, `search` (titulo/descricao contains).

## 3. Categorias & Projetos
- Nome único por usuário (unique index `UsuarioId+Nome`); trim; max 50/100.
- Cor deve ser hex `#RRGGBB` (regex `^#[0-9A-Fa-f]{6}$`), default `#6366F1`.
- Ao deletar categoria: `SetNull` nas tarefas (não cascade).
- Ao deletar projeto: `SetNull` nas tarefas ou bloquear se houver tarefas ativas (decisão: SetNull + permite).
- Projeto arquivado (`ArquivadoEm != null`) não aceita novas tarefas; retorna `400`.
- Limite: max 20 categorias e 20 projetos por usuário (evita abuso).

## 4. Hábitos & Streaks
- Nome único por usuário entre hábitos ativos (`ArquivadoEm is null`).
- `Frequencia = DiasEspecificos` exige `DiasSemanaBitmask != 0`; caso contrário deve ser `null`.
- `MetaSemanal` entre 1-7 se `Frequencia=Semanal`.
- **Check-in**: um registro por `(HabitoId, Data)` — upsert. `Data` é `DateOnly` (sem hora), não pode ser futura (> hoje).
- **Cálculo de streak** (Service):
  ```csharp
  // streakAtual = sequência contínua de dias concluídos terminando em hoje ou ontem
  // Se Frequencia=Diaria: conta dias consecutivos com Concluido=true
  // Se DiasEspecificos: conta apenas dias esperados (bitmask)
  // Se Semanal: conta semanas consecutivas onde registrosNaSemana >= MetaSemanal
  // maiorStreak = max histórico; recalculado a cada checkin/delete
  // totalConcluidos = count Concluido=true
  ```
- Ao deletar um `HabitoRegistro`, recalcular streaks.
- Habito inativo (`Ativo=false` ou arquivado) não aceita check-in.
- Todos os cálculos isolados por `UsuarioId` (via Habito.UsuarioId).

## 5. Eventos de Agenda
- `DataFim > DataInicio`; duração mínima 5 min, máxima 24h (se não `IsDiaInteiro`).
- `IsDiaInteiro` => `DataInicio` 00:00 e `DataFim` 23:59 do mesmo dia (UTC).
- **Anti-sobreposição**: avisar (warning) se novo evento sobrepõe outro do mesmo usuário no mesmo intervalo, mas **não bloquear** (retorna `201` com `warning` header).
- `LembreteMinutosAntes` se informado: entre 5 e 1440 (24h).
- `Status` default `Agendado`; só permite `Agendado -> Concluido/Cancelado`.
- Recorrência mesma regra de Tarefa.
- Filtro por intervalo `de/ate` usa `DataInicio` entre.

## 6. Comentários
- Conteúdo 1-500 chars, trim, não vazio.
- Só pode comentar em tarefa do próprio usuário (verifica `Tarefa.UsuarioId == usuarioId`).
- Só autor pode deletar (compara `Comentario.UsuarioId`).

## 7. Transversais
- Todos os `Guid` gerados com `Guid.NewGuid()` no Service/Mapper.
- `Trim()` em todos os strings de entrada.
- Paginação padrão `pageSize 20` se não informado.
- Logs de erro não expõem stack para cliente.
