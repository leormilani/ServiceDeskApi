# ServiceDeskApi

API REST para gerenciamento de chamados de suporte técnico, desenvolvida em **C# / .NET 10** com **Entity Framework Core** e persistência em **SQLite**.

O projeto foi estruturado com separação de responsabilidades (Models, DTOs, Services, Data e Controllers), validações de negócio e serialização de enums como texto para facilitar a integração e a leitura das respostas JSON.

## Tecnologias

- **.NET 10** (ASP.NET Core Web API)
- **Entity Framework Core 10**
- **SQLite**
- **REST Client** (`.http` para testes rápidos de endpoints)

## Estrutura do Projeto

```text
ServiceDeskApi/
├── Controllers/
│   └── ChamadosController.cs   # Endpoints REST
├── Data/
│   └── ServiceDeskDbContext.cs # Contexto do EF Core e mapeamento
├── DTOs/                       # Contratos de entrada e saída
├── Migrations/                 # Histórico de migrações do banco
├── Models/                     # Entidades e Enums de domínio
├── Services/
│   └── ChamadoService.cs       # Regras de negócio e persistência
├── appsettings.json            # Connection string do SQLite
├── Program.cs                  # Configuração de DI, JSON e DbContext
└── ServiceDeskApi.http         # Coleção de requisições para teste