# Help Desk MVC

Sistema de gerenciamento de chamados de suporte desenvolvido em **ASP.NET Core 8 MVC** com **PostgreSQL**, **Entity Framework Core** e **ASP.NET Core Identity**.

Projeto de portfólio que demonstra transferência de stack (versão .NET de um Help Desk API Java), cobrindo requisitos comuns de vagas .NET.

## Stack

| Tecnologia | Uso |
|---|---|
| C# 12 / .NET 8 | Linguagem e runtime |
| ASP.NET Core MVC | Views Razor, Controllers, Models |
| Entity Framework Core | ORM, migrations, LINQ |
| PostgreSQL 16 | Banco de dados |
| ASP.NET Core Identity | Login e autenticação |
| Bootstrap 5 | Interface responsiva |
| JavaScript (fetch) | Consumo da API REST interna |
| Docker Compose | PostgreSQL local |

## Funcionalidades

- CRUD completo de tickets (título, descrição, status, prioridade, datas)
- Login e cadastro de usuários (Identity)
- Listagem com filtros SQL por status, prioridade e busca textual
- Views Razor: Index, Create, Edit, Details, Delete
- API REST: `GET/POST /api/tickets`
- Seed automático com usuário admin e tickets de exemplo

## Arquitetura

```mermaid
flowchart TB
    Browser[Navegador] --> MVC[Controllers MVC]
    Browser --> API[API REST /api/tickets]
    MVC --> EF[Entity Framework Core]
    API --> EF
    EF --> PG[(PostgreSQL)]
    MVC --> Identity[ASP.NET Identity]
    Identity --> EF
```

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para PostgreSQL)
- Git

## Como rodar

### 1. Subir o PostgreSQL

```bash
cd HelpDeskMvc
docker compose up -d
```

### 2. Restaurar dependências e aplicar migrations

```bash
cd HelpDeskMvc
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update
```

> As migrations são aplicadas automaticamente na primeira execução via `SeedData`, mas o comando acima garante o banco antes de rodar.

### 3. Executar a aplicação

```bash
dotnet run --project HelpDeskMvc
```

Acesse: **https://localhost:7001** ou **http://localhost:5001**

### Credenciais de demonstração

| Campo | Valor |
|---|---|
| E-mail | `admin@helpdesk.com` |
| Senha | `Admin@123` |

## Endpoints da API

### GET /api/tickets

Lista todos os tickets. Aceita filtros opcionais:

```
GET /api/tickets?status=0&priority=2
```

| Parâmetro | Valores |
|---|---|
| `status` | 0=Aberto, 1=EmAndamento, 2=Resolvido, 3=Fechado |
| `priority` | 0=Baixa, 1=Media, 2=Alta, 3=Critica |

**Resposta (200):**

```json
[
  {
    "id": 1,
    "title": "Computador não liga",
    "description": "...",
    "status": "Aberto",
    "priority": "Alta",
    "createdAt": "2024-06-15T10:00:00Z",
    "updatedAt": null
  }
]
```

### GET /api/tickets/{id}

Retorna um ticket por ID.

### POST /api/tickets

Cria um ticket. **Requer autenticação** (faça login no site antes).

```json
{
  "title": "Novo chamado",
  "description": "Descrição do problema",
  "status": 0,
  "priority": 1
}
```

## Estrutura do projeto

```
HelpDeskMvc/
├── Controllers/
│   ├── Api/TicketsController.cs   # API REST
│   ├── TicketsController.cs       # CRUD MVC
│   ├── AccountController.cs       # Login/Register
│   └── HomeController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── Models/
│   ├── Ticket.cs
│   └── ApplicationUser.cs
├── Views/
│   └── Tickets/                   # Index, Create, Edit, Details, Delete
├── Migrations/                    # EF Core migrations
├── wwwroot/                       # CSS e JavaScript
├── docker-compose.yml
└── README.md
```

## Consultas SQL / LINQ

A listagem de tickets usa **LINQ** com filtros traduzidos para SQL pelo EF Core:

```csharp
query = query.Where(t => t.Status == status.Value);
query = query.Where(t =>
    EF.Functions.ILike(t.Title, $"%{search}%") ||
    EF.Functions.ILike(t.Description, $"%{search}%"));
```

## Commits semânticos (sugestão)

```
feat: adiciona CRUD de tickets
feat: implementa login com Identity
feat: adiciona API REST /api/tickets
fix: corrige filtro de prioridade
docs: atualiza README com endpoints
```

## Issues sugeridas (GitHub)

1. `feat: adicionar paginação na listagem de tickets`
2. `feat: exportar tickets para CSV`
3. `fix: validar título duplicado`
4. `docs: adicionar collection Postman`

## Licença

MIT — livre para uso em portfólio.
