# Ecossistema Organização Pessoal — Visão Geral

> Stack: .NET 10, EF Core 10.0.5, SQL Server (localdb), JWT Bearer, BCrypt, Scalar OpenAPI

## Objetivo
Evoluir o protótipo `ToDoList` (API + `ToDoListFront`) para um ecossistema completo sem quebrar integração existente.

## Princípio de compatibilidade
- Todos os endpoints legados (`/api/tarefa`, `/api/auth`, `/api/usuarios`, `/api/tarefas/{id}/comentarios`) permanecem 100% compatíveis.
- Novos campos em `Tarefa` são **opcionais** com defaults, o front antigo continua funcionando.
- Novos módulos são **aditivos** (novas tabelas, novos controllers), sem alterar contratos antigos.

## Módulos
| # | Módulo | Entidades | Prioridade |
|---|--------|-----------|------------|
| 1 | **Auth / Usuário** | `Usuario` | ✅ já existe — hardening |
| 2 | **Categorias & Projetos** | `Categoria`, `Projeto` | P1 — base para organizar |
| 3 | **Tarefas Avançada** | `Tarefa` + enums | P1 — valor imediato |
| 4 | **Hábitos & Streaks** | `Habito`, `HabitoRegistro` | P2 |
| 5 | **Agenda / Eventos** | `EventoAgenda` | P2 |

## Estrutura da pasta Docs
```
Docs/
  00-visao-geral.md       <- este arquivo
  01-banco-de-dados.md    <- Modelos/Entidades + diagrama ER
  02-rotas-rest.md        <- Especificação RESTful completa
  03-regras-de-negocio.md <- Validações e cálculos
  04-roadmap.md           <- Passos de implementação sem breaking change
```
