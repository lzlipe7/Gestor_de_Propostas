# Gestor de Propostas Comerciais Inteligente - Exemplo Hexagonal (Ports & Adapters)

Estrutura proposta (simplificada) criada para Visual Studio 2022 / VS Code:

- Application.Core (Class Library - domínio / entidades / ports de saída)
- Application.Ports (Class Library - casos de uso / ports de entrada)
- Infrastructure (Class Library - adaptadores: EF Core + OpenAI)
- WebApi (ASP.NET Core Web API - camada de apresentação / DI / controllers)

.NET target: net7.0 (ajuste no csproj se quiser net8.0)
EF Core: Microsoft.EntityFrameworkCore (exemplo com SQL Server)
OpenAI: uso via HttpClient (configurado em appsettings.json)

## Como abrir
### Visual Studio 2022
1. Abra a pasta `gestor_propostas` ou crie uma solução:
   ```bash
   cd gestor_propostas
   dotnet new sln -n GestorPropostas
   dotnet sln add WebApi/WebApi.csproj Application.Core/Application.Core.csproj Application.Ports/Application.Ports.csproj Infrastructure/Infrastructure.csproj
   ```
2. Abra `GestorPropostas.sln` no Visual Studio 2022.

### VS Code
1. Instale a extensão C# (OmniSharp).
2. Abra a pasta `gestor_propostas` no VS Code.
3. Use o terminal integrado para executar comandos `dotnet`:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project WebApi
   ```

## Banco de dados / Migrations (EF Core)
Exemplo (no terminal):
```bash
cd Infrastructure
dotnet tool install --global dotnet-ef --version 7.*
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project WebApi --output-dir Migrations
dotnet ef database update --project Infrastructure --startup-project WebApi
```
(Se preferir, execute os comandos a partir da raiz com paths relativos.)

## appsettings.json
Preencha `ConnectionStrings:DefaultConnection` com sua string do SQL Server.
Preencha `OpenAI:ApiKey` com sua chave da OpenAI.

## Observações
- Incluí exemplos mínimos de implementação; ajuste e adicione sua lógica de negócio real.
- A pasta `Infrastructure/Migrations` contém apenas instrução — gere migrations reais com `dotnet ef`.
