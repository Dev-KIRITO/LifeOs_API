# 01 — Estrutura do Banco de Dados

## Diagrama ER (textual)
```
Usuario 1──N Tarefa
Usuario 1──N Categoria
Usuario 1──N Projeto
Usuario 1──N Habito
Usuario 1──N EventoAgenda
Usuario 1──N Comentario

Categoria 1──N Tarefa (opcional)
Projeto 1──N Tarefa (opcional)
Tarefa 1──N Comentario
Habito 1──N HabitoRegistro
```

## Enums

```csharp
// Models/Enums/PrioridadeTarefa.cs
public enum PrioridadeTarefa { Baixa = 0, Media = 1, Alta = 2, Urgente = 3 }

// Models/Enums/StatusTarefa.cs
public enum StatusTarefa { Pendente = 0, EmAndamento = 1, Concluida = 2, Cancelada = 3, Adiada = 4 }

// Models/Enums/RecorrenciaTipo.cs
public enum RecorrenciaTipo { Nenhuma = 0, Diaria = 1, Semanal = 2, Mensal = 3, Anual = 4, Custom = 5 }

// Models/Enums/FrequenciaHabito.cs
public enum FrequenciaHabito { Diaria = 0, Semanal = 1, DiasEspecificos = 2 }

// Models/Enums/StatusEvento.cs
public enum StatusEvento { Agendado = 0, Concluido = 1, Cancelado = 2 }
```

## Entidades

### Usuario (existente, expandido)
```csharp
public class Usuario {
  Guid Id PK
  string Nome (max 100, required)
  string Email (unique index, required)
  string PasswordHash
  DateTime CriadoEm
  // N: Tarefas, Comentarios, Categorias, Projetos, Habitos, Eventos
}
```

### Categoria
```csharp
public class Categoria {
  Guid Id PK
  Guid UsuarioId FK -> Usuario (Cascade)
  string Nome (max 50, required)
  string Cor (hex #RRGGBB, default #6366F1)
  string? Icone (ex: "work", "home")
  DateTime CriadoEm
  // unique: (UsuarioId, Nome)
}
```

### Projeto
```csharp
public class Projeto {
  Guid Id PK
  Guid UsuarioId FK -> Usuario (Cascade)
  string Nome (max 100, required)
  string? Descricao (max 500)
  string Cor (hex)
  DateTime CriadoEm
  DateTime? ArquivadoEm (null = ativo)
  // unique: (UsuarioId, Nome)
}
```

### Tarefa (enriquecida, compatível)
```csharp
public class Tarefa {
  Guid Id PK
  string Titulo (max 200, required)
  string? Descricao
  bool Concluida // LEGADO — mantido p/ compatibilidade; sync com Status
  StatusTarefa Status (default Pendente)
  PrioridadeTarefa Prioridade (default Media)
  DateTime DataCriacao
  DateTime? AtualizadaEm
  DateTime? DataVencimento
  DateTime? DataConclusao (auto set quando Status=Concluida)
  RecorrenciaTipo Recorrencia (default Nenhuma)
  int? RecorrenciaIntervalo (ex: a cada 2 dias)
  Guid UsuarioId FK (Cascade)
  Guid? CategoriaId FK (SetNull)
  Guid? ProjetoId FK (SetNull)
  // N: Comentarios
  // indexes: (UsuarioId, Status), (UsuarioId, DataVencimento), (ProjetoId), (CategoriaId)
}
```

### Habito
```csharp
public class Habito {
  Guid Id PK
  Guid UsuarioId FK (Cascade)
  string Nome (max 100, required)
  string? Descricao
  string Cor
  string? Icone
  FrequenciaHabito Frequencia
  int? DiasSemanaBitmask // bitmask Seg=1<<0 ... Dom=1<<6, usado se Frequencia=DiasEspecificos
  int MetaSemanal (default 1, p/ Frequencia=Semanal)
  bool Ativo (default true)
  int StreakAtual (calculado, persistido)
  int MaiorStreak (calculado, persistido)
  DateTime CriadoEm
  DateTime? ArquivadoEm
  // unique: (UsuarioId, Nome) where ArquivadoEm is null
  // 1:N HabitoRegistros
}
```

### HabitoRegistro (um por dia por hábito)
```csharp
public class HabitoRegistro {
  Guid Id PK
  Guid HabitoId FK (Cascade)
  DateOnly Data // data local do usuário (sem hora)
  bool Concluido
  string? Observacao (max 500)
  DateTime CriadoEm
  // unique: (HabitoId, Data)
  // index: (HabitoId, Data desc)
}
```

### EventoAgenda
```csharp
public class EventoAgenda {
  Guid Id PK
  Guid UsuarioId FK (Cascade)
  string Titulo (max 150, required)
  string? Descricao
  string? Local
  DateTime DataInicio (UTC)
  DateTime DataFim (UTC) // valida DataFim > DataInicio
  bool IsDiaInteiro
  string Cor
  StatusEvento Status
  int? LembreteMinutosAntes (null = sem lembrete)
  bool Recorrente (se true, ver RecorrenciaTipo/Intervalo)
  RecorrenciaTipo? Recorrencia
  int? RecorrenciaIntervalo
  DateTime CriadoEm
  DateTime? AtualizadoEm
  // index: (UsuarioId, DataInicio), (UsuarioId, Status)
}
```

### Comentario (existente, sem alteração)
```csharp
public class Comentario {
  Guid Id PK
  string Conteudo
  DateTime CriadoEm
  Guid TarefaId FK (Cascade)
  Guid UsuarioId FK (NoAction)
}
```

## Configuração no AppDbContext (OnModelCreating)
- `Usuario.Email` unique index.
- `Categoria (UsuarioId, Nome)` unique.
- `Projeto (UsuarioId, Nome)` unique.
- `HabitoRegistro (HabitoId, Data)` unique.
- `Tarefa` — FKs opcionais para Categoria/Projeto com `SetNull`.
- Conversão `DateOnly` para `HabitoRegistro.Data` via ValueConverter.
- `EventoAgenda` validação de intervalo no Service (não no DB).

## Migration
```
dotnet ef migrations add EcossistemaOrganizacaoPessoal
dotnet ef database update
```
