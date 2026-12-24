# TYPE_DATETIME_DATEONLY

## 1. Objetivo

Este documento especifica o comportamento da família de métodos `WhereDate` do pacote **Canducci.EntityFramework.Queries**.

A proposta é permitir filtros de data expressivos, informando:
- A propriedade de data da entidade.
- Um valor ou os componentes da data que representam a intenção da consulta.

A biblioteca deve construir árvores de expressão compatíveis com `IQueryable<TEntity>`, preservando a execução no provedor LINQ/EF Core. Os filtros não devem materializar os registros nem executar avaliações em memória.

## 2. API proposta

O nome escolhido para a família de métodos é `WhereDate`, evitando conflito conceitual com o operador `Where` de `System.Linq`.

Exemplos de uso:

```csharp
query.WhereDate(c => c.CreatedAt, createdAt);
query.WhereDate(c => c.CreatedAt, year);
query.WhereDate(c => c.CreatedAt, month, year);
query.WhereDate(c => c.CreatedAt, day, month, year);
```

A API deve oferecer overloads para propriedades `DateTime`, `DateTime?`, `DateOnly` e `DateOnly?`, respeitando as operações aplicáveis a cada tipo.

## 3. Regras para DateTime e DateTime?

### 3.1. Data e horário exatos

Assinatura conceitual:

```csharp
query.WhereDate(c => c.CreatedAt, dateTime);
```

Compara a data e o horário completos, incluindo frações de segundo presentes no valor informado.

Equivalente conceitual:

```csharp
query.Where(c => c.CreatedAt == dateTime);
```

### 3.2. Ano

```csharp
query.WhereDate(c => c.CreatedAt, year);
```

Seleciona todo o ano informado.

Intervalo:
- Início inclusivo: 1º de janeiro do ano, às 00:00:00.
- Fim exclusivo: 1º de janeiro do ano seguinte, às 00:00:00.

Predicado conceitual:

```csharp
c => c.CreatedAt >= start && c.CreatedAt < end
```

### 3.3. Mês e ano

```csharp
query.WhereDate(c => c.CreatedAt, month, year);
```

Seleciona todo o mês informado.

Intervalo:
- Início inclusivo: primeiro dia do mês, à meia-noite.
- Fim exclusivo: primeiro dia do mês seguinte, à meia-noite.

### 3.4. Dia, mês e ano

```csharp
query.WhereDate(c => c.CreatedAt, day, month, year);
```

Seleciona todo o dia informado, independentemente do horário armazenado.

Intervalo:
- Início inclusivo: dia informado, às 00:00:00.
- Fim exclusivo: dia seguinte, às 00:00:00.

### 3.5. Dia, mês, ano e hora

```csharp
query.WhereDate(c => c.CreatedAt, day, month, year, hour);
```

Seleciona a hora inteira, incluindo todos os minutos, segundos e frações de segundo.

Intervalo:
- Início inclusivo: data e hora informadas, com minuto e segundo iguais a zero.
- Fim exclusivo: uma hora após o início.

### 3.6. Dia, mês, ano, hora e minuto

```csharp
query.WhereDate(c => c.CreatedAt, day, month, year, hour, minute);
```

Seleciona o minuto inteiro, incluindo todos os segundos e frações de segundo.

Intervalo:
- Início inclusivo: data e hora informadas, com segundo igual a zero.
- Fim exclusivo: um minuto após o início.

### 3.7. Dia, mês, ano, hora, minuto e segundo

```csharp
query.WhereDate(c => c.CreatedAt, day, month, year, hour, minute, second);
```

Seleciona o segundo inteiro, incluindo todas as frações de segundo daquele segundo.

Intervalo:
- Início inclusivo: data e horário informados, com frações de segundo iguais a zero.
- Fim exclusivo: um segundo após o início.

## 4. Regras para DateOnly e DateOnly?

`DateOnly` representa somente uma data. Não possui horário, minuto ou segundo.

### 4.1. Data exata

```csharp
query.WhereDate(c => c.CreatedDate, dateOnly);
```

Compara a data completa.

### 4.2. Ano

```csharp
query.WhereDate(c => c.CreatedDate, year);
```

Seleciona todas as datas do ano informado.

### 4.3. Mês e ano

```csharp
query.WhereDate(c => c.CreatedDate, month, year);
```

Seleciona todas as datas do mês informado.

### 4.4. Dia, mês e ano

```csharp
query.WhereDate(c => c.CreatedDate, day, month, year);
```

Compara a data informada.

Não devem existir overloads com hora, minuto ou segundo para propriedades `DateOnly`, pois esses componentes não fazem parte do tipo.

## 5. Intervalos explícitos

A família deve considerar overloads para receber limites explícitos:

```csharp
query.WhereDate(c => c.CreatedAt, startDateTime, endDateTime);
query.WhereDate(c => c.CreatedDate, startDateOnly, endDateOnly);
```

Regra proposta: intervalo semiaberto, com início inclusivo e fim exclusivo:

```csharp
c => c.CreatedAt >= startDateTime && c.CreatedAt < endDateTime
```

O mesmo princípio se aplica a `DateOnly`.

Essa regra permite compor períodos consecutivos sem sobreposição e evita depender da precisão máxima suportada pelo banco de dados.

## 6. Propriedades nullable

Todos os filtros aplicáveis devem funcionar tanto para propriedades não nullable quanto nullable:
- `DateTime` e `DateTime?`.
- `DateOnly` e `DateOnly?`.

Quando o valor informado não for nulo, comparações por igualdade ou intervalo naturalmente não selecionam linhas cuja coluna seja `NULL`. Não é necessário adicionar manualmente uma condição redundante de não nulidade.

O comportamento para pesquisar explicitamente valores nulos deve ser definido separadamente, sem introduzir ambiguidades nos overloads desta especificação.

## 7. Requisitos de implementação

1. Receber e retornar `IQueryable<TEntity>`.
2. Receber a propriedade por `Expression<Func<TEntity, TProperty>>`.
3. Construir árvores de expressão; não compilar o seletor para um delegate.
4. Não chamar `ToList`, `AsEnumerable` ou qualquer operação que materialize a consulta.
5. Não executar filtros em memória.
6. Manter a expressão traduzível pelos provedores LINQ/EF Core suportados.
7. Comparar a coluna diretamente com limites, usando `>=` e `<` para períodos.
8. Evitar aplicar `Year`, `Month`, `Day`, `Hour`, `Minute` ou `Second` sobre a coluna nas consultas por componentes. A construção de limites permite melhor aproveitamento de índices.
9. Validar os componentes informados usando as regras do calendário .NET. Valores inválidos devem lançar uma exceção de argumento apropriada antes da execução da consulta.
10. Preservar a composição com outros filtros LINQ.

## 8. Precisão e limites

Os filtros por componentes representam períodos completos, não comparações por igualdade parcial.

Exemplos:
- Ano: [início do ano, início do próximo ano).
- Mês: [início do mês, início do próximo mês).
- Dia: [início do dia, início do próximo dia).
- Hora: [início da hora, início da próxima hora).
- Minuto: [início do minuto, início do próximo minuto).
- Segundo: [início do segundo, início do próximo segundo).

O uso de limite final exclusivo evita expressões frágeis como "23:59:59.9999999", cuja precisão pode variar entre provedores e tipos de coluna.

## 9. Ordem dos parâmetros

A ordem dos componentes segue esta convenção:
- Ano: `year`.
- Mês e ano: `month, year`.
- Dia, mês e ano: `day, month, year`.
- Data e hora: `day, month, year, hour`.
- Data, hora e minuto: `day, month, year, hour, minute`.
- Data, hora, minuto e segundo: `day, month, year, hour, minute, second`.

Essa ordem mantém os componentes da data agrupados e acrescenta progressivamente os componentes de horário.

## 10. Exemplos completos

```csharp
// DateTime: igualdade exata de data e horário.
query.WhereDate(c => c.CreatedAt, new DateTime(1980, 1, 3, 13, 40, 0));

// DateTime: ano inteiro.
query.WhereDate(c => c.CreatedAt, 2025);

// DateTime: janeiro de 2025.
query.WhereDate(c => c.CreatedAt, 1, 2025);

// DateTime: dia 3 de janeiro de 1980.
query.WhereDate(c => c.CreatedAt, 3, 1, 1980);

// DateTime: hora das 13h do dia 3 de janeiro de 1980.
query.WhereDate(c => c.CreatedAt, 3, 1, 1980, 13);

// DateTime: minuto 13:40.
query.WhereDate(c => c.CreatedAt, 3, 1, 1980, 13, 40);

// DateTime: segundo 13:40:05.
query.WhereDate(c => c.CreatedAt, 3, 1, 1980, 13, 40, 5);

// DateOnly: data exata.
query.WhereDate(c => c.CreatedDate, new DateOnly(1980, 1, 3));

// DateOnly: ano inteiro.
query.WhereDate(c => c.CreatedDate, 2025);

// DateOnly: janeiro de 2025.
query.WhereDate(c => c.CreatedDate, 1, 2025);

// DateOnly: data específica.
query.WhereDate(c => c.CreatedDate, 3, 1, 1980);
```

## 11. Matriz de suporte proposta

| Tipo da propriedade | Igualdade exata | Ano | Mês/ano | Dia/mês/ano | Hora | Minuto | Segundo | Intervalo |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| `DateTime` | Sim | Sim | Sim | Sim | Sim | Sim | Sim | Sim |
| `DateTime?` | Sim | Sim | Sim | Sim | Sim | Sim | Sim | Sim |
| `DateOnly` | Sim | Sim | Sim | Sim | Não | Não | Não | Sim |
| `DateOnly?` | Sim | Sim | Sim | Sim | Não | Não | Não | Sim |

## 12. Pontos para decisão antes da implementação

Os itens abaixo precisam ser confirmados ou documentados antes de serem tratados como contrato definitivo da API:

1. **Compatibilidade de frameworks:** definir os Target Frameworks e versões mínimas do EF Core para suporte a `DateOnly`.
2. **Provedores:** validar tradução SQL em cada provedor oficialmente suportado. O suporte a `DateOnly` varia conforme a versão do EF Core e do provedor.
3. **DateTime.Kind e fusos horários:** os filtros não devem converter fusos horários implicitamente. A semântica de UTC/local deve ser responsabilidade do chamador ou de uma regra explícita futura.
4. **Limite máximo do calendário:** operações que calculam o próximo ano, mês, dia, hora, minuto ou segundo precisam tratar corretamente os limites representáveis pelos tipos .NET.
5. **Intervalos inválidos:** definir se fim anterior ao início será rejeitado (recomendado).
6. **Valores nulos:** definir futuramente uma API explícita para procurar registros com valor nulo, caso necessário.

---

**Status:** especificação inicial proposta. Nenhuma implementação é definida por este documento até que as decisões pendentes sejam confirmadas.
