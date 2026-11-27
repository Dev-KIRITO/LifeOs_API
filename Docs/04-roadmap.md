# 04 — Roadmap de Implementação (sem breaking change)

## Ordem de prioridade

### Fase 0 — Hardening (1 dia)
- [x] Garantir `Usuario.Email` unique index + lower.
- [x] Padronizar `ApiBehaviorOptions` já existe.
- Documentar `Docs/` (este roadmap).

### Fase 1 — Categorias & Projetos (2 dias) ⭐ P1
**Por quê primeiro:** base para organizar tarefas, sem dependência, zero impacto no front.
1. Criar Enums (Prioridade, Status, etc.)
2. Criar `Categoria` + `Projeto` entities
3. `AppDbContext` DbSets + OnModelCreating (SetNull, unique)
4. DTOs/Mappers, Services, Controllers `/api/categorias`, `/api/projetos`
5. Migration `AddCategoriasProjetos` + `database update`
6. Testar com Scalar: criar categoria, criar projeto

### Fase 2 — Tarefas Avançada (2 dias) ⭐ P1
**Compatibilidade:** manter `TarefaController` rota `/api/tarefa` e campos legados.
1. Enriquecer `Tarefa` com novos campos opcionais (nullable/default)
2. Atualizar `TarefaCreateDto/UpdateDto/ResponseDto` com campos opcionais
3. Atualizar `TarefaMapper` para sync `Concluida <-> Status`
4. Atualizar `TarefaService` com validações (duplicidade, categoria/projeto ownership, recorrência, filtros)
5. Migration `EnriquecerTarefas`
6. Validar `ToDoListFront` ainda cria/lista tarefas só com `{titulo, descricao}`

### Fase 3 — Hábitos & Streaks (3 dias) P2
1. Entities `Habito` + `HabitoRegistro` (DateOnly converter)
2. Service com cálculo de streak (diária, dias específicos, semanal)
3. Controllers `/api/habitos` + `/api/habitos/{id}/checkin`
4. Migration `AddHabitos`
5. Testes de streak: sequência 3 dias, falha 1 dia, recupera

### Fase 4 — Agenda / Eventos (2 dias) P2
1. Entity `EventoAgenda`
2. Service com validação `DataFim > DataInicio`, anti-sobreposição warning
3. Controller `/api/eventos` com filtros `de/ate`
4. Migration `AddEventos`

### Fase 5 — Polimento
- Paginação + search em todos os lists
- Documentação Scalar completa (annotations)
- Testes manuais com `ToDoList.http`

---

## Como não quebrar o ToDoListFront
1. **Nunca remover campo** de `TarefaResponseDto` (manter `concluida`).
2. **Novos campos nullable/default** — front antigo ignora.
3. **Rotas novas** não conflitam com `/api/tarefa`.
4. **Rodar front após cada fase** e testar fluxo: login -> criar tarefa -> listar -> concluir.
5. Feature flags não necessárias; aditivo é suficiente.

## Comandos
```powershell
dotnet build
dotnet ef migrations add <Nome> --project ToDoList.csproj
dotnet ef database update
dotnet run --launch-profile http
```
