# MainArch

A .NET 8 Web API project structured around Clean Architecture principles. The solution separates domain rules, application logic, infrastructure concerns, and the presentation layer to keep the codebase maintainable and easy to extend.

## Architecture

```text
MainArch.Presentation
        ↓
MainArch.Infrastructure
        ↓
MainArch.Application
        ↓
MainArch.Domain
```

- **Domain** — core entities and domain types
- **Application** — services, DTOs, validation, and mapping
- **Infrastructure** — persistence, repositories, SQL Server, and Entity Framework Core
- **Presentation** — ASP.NET Core Web API endpoints and application configuration
- **ProblemSolvingCodes** — a separate project for algorithms and problem-solving exercises

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- Microsoft SQL Server
- Swagger / OpenAPI
- FluentValidation
- AutoMapper
- ASP.NET Core rate limiting

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Microsoft SQL Server

### Run locally

```bash
git clone https://github.com/Tokaessam81/MainArch.git
cd MainArch
dotnet restore
dotnet build
dotnet run --project MainArch.Presentation
```

Update the database connection string in the presentation project's configuration before running the API.

When the application starts, open the Swagger endpoint shown in the console to explore the available API operations.

## Why This Project

This repository demonstrates practical separation of concerns and dependency direction in a modern .NET solution. Each layer has a focused responsibility, making the project easier to test, maintain, and evolve.

## Author

**Toqa Essam**

- GitHub: [@Tokaessam81](https://github.com/Tokaessam81)
