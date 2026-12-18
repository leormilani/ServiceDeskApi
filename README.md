# ServiceDesk API

API REST de gerenciamento de chamados técnicos e comentários construída em **.NET 10**, **EF Core 10** e **SQLite**, organizada em solução com testes automatizados em **xUnit**.

## Stack e recursos

* **.NET 10** com controllers e `JsonStringEnumConverter` para serialização legível de enums
* **EF Core 10 + SQLite** com migrations e relacionamento em cascata para comentários de chamados
* **Consulta e paginação** com filtros por status, prioridade e busca textual
* **Tratamento global de erros** via `ProblemDetails`
* **Documentação nativa OpenAPI** (`AddOpenApi()` / `MapOpenApi()` em ambiente de desenvolvimento)
* **Testes automatizados com xUnit** usando SQLite em memória (`DataSource=:memory:`)

## Estrutura do repositório

```text
ServiceDesk/
├── ServiceDesk.sln
├── ServiceDeskApi/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   └── Program.cs
└── ServiceDeskApi.Tests/
    └── ChamadoServiceTests.cs
