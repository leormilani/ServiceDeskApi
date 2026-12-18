# API do ServiceDesk

[![.NET Tests](https://github.com/leormilani/ServiceDeskApi/actions/workflows/dotnet-test.yml/badge.svg)](https://github.com/leormilani/ServiceDeskApi/actions/workflows/dotnet-test.yml)

API REST para gestão de chamados técnicos e comentários, desenvolvida em **.NET 10**, **Entity Framework Core 10** e **SQLite**, organizada numa solução com testes automatizados em **xUnit**.

## Stack e recursos

- **.NET 10** (ASP.NET Core Web API) com controladores e `JsonStringEnumConverter`
- **EF Core 10 + SQLite** com migrações e relação em cascata para comentários de chamados
- **Consulta e paginação** com filtros por estado, prioridade e pesquisa textual
- **Tratamento global de erros** via `ProblemDetails`
- **Documentação nativa OpenAPI** (`AddOpenApi()` / `MapOpenApi()` em ambiente de desenvolvimento)
- **Testes automatizados com xUnit** usando SQLite em memória (`DataSource=:memory:`)

## Estrutura do repositório

```text
ServiceDesk/
├── .github/workflows/dotnet-test.yml
├── ServiceDesk.slnx
├── API do ServiceDesk/
│   ├── Controllers/ChamadosController.cs
│   ├── Data/ServiceDeskDbContext.cs
│   ├── DTOs/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/ChamadoService.cs
│   ├── appsettings.json
│   ├── Program.cs
│   └── ServiceDeskApi.http
└── ServiceDeskApi.Tests/
    └── ChamadoServiceTests.cs

## Como executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Ferramenta `dotnet-ef` (opcional, para aplicar migrações manualmente): `dotnet tool install --global dotnet-ef`

### Executar os testes
## Como executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Ferramenta `dotnet-ef` (opcional, para aplicar migrações manualmente): `dotnet tool install --global dotnet-ef`

### Executar os testes

```powershell
dotnet test ServiceDesk.slnx
