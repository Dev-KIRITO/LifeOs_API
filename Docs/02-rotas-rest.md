# 02 — Especificação RESTful

Base URL: `http://localhost:5026`
Auth: `Authorization: Bearer <JWT>` exceto `POST /api/auth/register` e `POST /api/auth/login`

Todos os responses de lista suportam `?page=1&pageSize=20&search=&sort=` opcionalmente. IDs são `Guid`.

---

## 1. Auth / Usuários

| Método | URI | Auth | Body | Response |
|--------|-----|------|------|----------|
| POST | `/api/auth/register` | não | `UsuarioCreateDto` | `201 UsuarioResponseDto` |
| POST | `/api/auth/login` | não | `LoginDto {email, senha}` | `200 {token, usuario}` |
| GET | `/api/auth/{id}` | sim | — | `200 UsuarioResponseDto` |
| GET | `/api/usuarios` | sim | — | `200 UsuarioResponseDto[]` |
| GET | `/api/usuarios/{id}` | sim | — | `200 UsuarioResponseDto` |

### Payloads
```json
// POST /api/auth/register
{ "nome": "Ana", "email": "ana@mail.com", "senha": "123456" }
// Response 201
{ "id": "guid", "nome": "Ana", "email": "ana@mail.com" }

// POST /api/auth/login
{ "email": "ana@mail.com", "senha": "123456" }
// Response 200
{ "token": "eyJ...", "usuario": { "id": "guid", "nome": "Ana", "email": "ana@mail.com" } }
```

---

## 2. Categorias

| Método | URI | Body | Response |
|--------|-----|------|----------|
| GET | `/api/categorias` | — | `200 CategoriaResponseDto[]` |
| GET | `/api/categorias/{id}` | — | `200 CategoriaResponseDto` |
| POST | `/api/categorias` | `CategoriaCreateDto {nome, cor, icone}` | `201 CategoriaResponseDto` |
| PUT | `/api/categorias/{id}` | `CategoriaUpdateDto` | `200 CategoriaResponseDto` |
| DELETE | `/api/categorias/{id}` | — | `204` |

```json
// CategoriaCreateDto
{ "nome": "Trabalho", "cor": "#6366F1", "icone": "briefcase" }
// Response
{ "id": "guid", "nome": "Trabalho", "cor": "#6366F1", "icone": "briefcase", "criadoEm": "2026-08-27T..." }
```

---

## 3. Projetos

| Método | URI | Body | Response |
|--------|-----|------|----------|
| GET | `/api/projetos` | — | `200 ProjetoResponseDto[]` |
| GET | `/api/projetos/{id}` | — | `200 ProjetoResponseDto + tarefas[]` |
| POST | `/api/projetos` | `ProjetoCreateDto {nome, descricao, cor}` | `201` |
| PUT | `/api/projetos/{id}` | `ProjetoUpdateDto` | `200` |
| DELETE | `/api/projetos/{id}` | — | `204` |
| POST | `/api/projetos/{id}/arquivar` | — | `200` |
| POST | `/api/projetos/{id}/desarquivar` | — | `200` |

---

## 4. Tarefas (enriquecida, compatível com front legado)

| Método | URI | Query | Body | Response |
|--------|-----|-------|------|----------|
| GET | `/api/tarefa` | `?status=&prioridade=&categoriaId=&projetoId=&vencimentoAte=&concluida=&search=` | — | `200 TarefaResponseDto[]` |
| GET | `/api/tarefa/{id}` | — | — | `200 TarefaResponseDto` |
| POST | `/api/tarefa` | — | `TarefaCreateDto` | `201 TarefaResponseDto` |
| PUT | `/api/tarefa/{id}` | — | `TarefaUpdateDto` | `200 TarefaResponseDto` |
| DELETE | `/api/tarefa/{id}` | — | — | `204` |
| PATCH | `/api/tarefa/{id}/status` | — | `{status: 2}` | `200` |
| POST | `/api/tarefa/{id}/duplicar` | — | — | `201` |

### Compatibilidade
O front antigo envia apenas `{titulo, descricao}` — ainda funciona. Novos campos são opcionais.

```json
// TarefaCreateDto (novo, todos opcionais exceto titulo)
{
  "titulo": "Estudar EF Core",
  "descricao": "cap 3",
  "prioridade": 2, // 0 Baixa 1 Media 2 Alta 3 Urgente
  "status": 0, // 0 Pendente 1 EmAndamento 2 Concluida
  "dataVencimento": "2026-09-01T00:00:00Z",
  "categoriaId": "guid | null",
  "projetoId": "guid | null",
  "recorrencia": 0,
  "recorrenciaIntervalo": null
}
// TarefaResponseDto
{
  "id": "guid", "titulo": "...", "descricao": "...",
  "concluida": false, // legado = status==2
  "status": 0, "prioridade": 1,
  "dataCriacao": "...", "atualizadaEm": "...",
  "dataVencimento": "...", "dataConclusao": null,
  "recorrencia": 0, "recorrenciaIntervalo": null,
  "categoriaId": null, "projetoId": null, "usuarioId": "guid"
}
```

---

## 5. Comentários (existente)

| Método | URI | Body | Response |
|--------|-----|------|----------|
| GET | `/api/tarefas/{tarefaId}/comentarios` | — | `200 ComentarioResponseDto[]` |
| POST | `/api/tarefas/{tarefaId}/comentarios` | `ComentarioCreateDto {conteudo}` | `201` |
| DELETE | `/api/tarefas/{tarefaId}/comentarios/{id}` | — | `204` |

---

## 6. Hábitos & Streaks

| Método | URI | Body | Response |
|--------|-----|------|----------|
| GET | `/api/habitos` | — | `200 HabitoResponseDto[]` (com streakAtual, maiorStreak) |
| GET | `/api/habitos/{id}` | — | `200 HabitoResponseDto` |
| POST | `/api/habitos` | `HabitoCreateDto` | `201` |
| PUT | `/api/habitos/{id}` | `HabitoUpdateDto` | `200` |
| DELETE | `/api/habitos/{id}` | — | `204` |
| POST | `/api/habitos/{id}/checkin` | `{data: "2026-08-27", concluido: true}` | `200 HabitoRegistroResponseDto` |
| DELETE | `/api/habitos/{id}/checkin/{data}` | — | `204` |
| GET | `/api/habitos/{id}/registros?de=2026-08-01&ate=2026-08-31` | — | `200 HabitoRegistroResponseDto[]` |
| GET | `/api/habitos/{id}/streak` | — | `200 {streakAtual, maiorStreak, totalConcluidos}` |

```json
// HabitoCreateDto
{
  "nome": "Beber água",
  "descricao": "2L por dia",
  "cor": "#06B6D4",
  "icone": "droplet",
  "frequencia": 0, // 0 Diaria 1 Semanal 2 DiasEspecificos
  "diasSemana": [1,2,3,4,5], // seg-sex, se frequencia=2
  "metaSemanal": 5
}
```

---

## 7. Agenda / Eventos

| Método | URI | Body | Response |
|--------|-----|------|----------|
| GET | `/api/eventos` | `?de=2026-08-01&ate=2026-08-31&status=` | `200 EventoResponseDto[]` |
| GET | `/api/eventos/{id}` | — | `200 EventoResponseDto` |
| POST | `/api/eventos` | `EventoCreateDto` | `201` |
| PUT | `/api/eventos/{id}` | `EventoUpdateDto` | `200` |
| DELETE | `/api/eventos/{id}` | — | `204` |
| PATCH | `/api/eventos/{id}/status` | `{status: 1}` | `200` |

```json
// EventoCreateDto
{
  "titulo": "Reunião sprint",
  "descricao": "Review",
  "local": "Sala 3",
  "dataInicio": "2026-08-28T14:00:00Z",
  "dataFim": "2026-08-28T15:00:00Z",
  "isDiaInteiro": false,
  "cor": "#F59E0B",
  "lembreteMinutosAntes": 15,
  "recorrente": false
}
```

---

## Códigos de erro padronizados
```json
{ "message": "Falha de validação.", "errors": { "Titulo": ["Título é obrigatório"] } }
{ "message": "Recurso não encontrado." }
{ "message": "Acesso negado." } // 403 Forbid quando tenta acessar recurso de outro usuário
```
