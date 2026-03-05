# CsharpAPI

API REST em **ASP.NET Core 8 (Web API)** para cadastro de personagens, utilizando:

* Arquitetura em camadas no estilo **MVC para APIs** (Controllers + Models)
* **Entity Framework Core** como ORM
* **MySQL** como banco de dados (provider Pomelo)
* **Swagger/OpenAPI** para documentação e testes dos endpoints

## Objetivo do projeto

O projeto expõe operações de CRUD para a entidade `Personagem`, persistindo dados no banco `BreakingBad`.

## Stack e dependências

Principais pacotes (arquivo `CsharpAPI.csproj`):

* `Microsoft.EntityFrameworkCore` `8.0.8`
* `Microsoft.EntityFrameworkCore.Tools` `8.0.8`
* `Pomelo.EntityFrameworkCore.MySql` `8.0.2`
* `Swashbuckle.AspNetCore` `6.5.0`
* `Microsoft.AspNetCore.OpenApi` `8.0.8`

Runtime alvo:

* `.NET 8` (`net8.0`)

## Estrutura do projeto

```text
CsharpAPI/
|-- Controllers/
|   └── PersonagensController.cs
|-- Data/
|   └── AppDbContext.cs
|-- Models/
|   └── Personagem.cs
|-- Migrations/
|   |-- 20260305022628_Inicial.cs
|   └── AppDbContextModelSnapshot.cs
|-- Properties/
|   └── launchSettings.json
|-- appsettings.json
|-- Program.cs
└── CsharpAPI.csproj
```

## Funcionamento da aplicação

### 1. Inicialização (Program.cs)

No bootstrap da aplicação:

* Registra controllers: `AddControllers()`
* Habilita documentação Swagger: `AddEndpointsApiExplorer()` e `AddSwaggerGen()`
* Lê a connection string `AppDbConnectionString` do `appsettings.json`
* Registra `AppDbContext` com `UseMySql(..., ServerVersion.AutoDetect(...))`
* Em ambiente `Development`, habilita Swagger UI: `UseSwagger()` e `UseSwaggerUI()`
* Mapeia endpoints de controller: `MapControllers()`

### 2. Modelagem (Model)

A entidade `Personagem` (`Models/Personagem.cs`) contém:

* `Id` (chave primária)
* `Nome` (obrigatório, mínimo 3 e máximo 50)
* `Tipo`

Validações são feitas com **Data Annotations**:

* `[Required]`
* `[MinLength]`
* `[MaxLength]`

### 3. Persistência (Entity Framework Core)

`Data/AppDbContext.cs` define:

* `DbSet<Personagem> BreakingBad`

Esse `DbSet` representa a tabela `BreakingBad` no MySQL.

### 4. Migrações

A migration inicial (`Migrations/20260305022628_Inicial.cs`) cria a tabela `BreakingBad` com:

* `Id` auto incremento
* `Nome`
* `Tipo`

## Técnicas de MVC usadas no projeto

Embora seja uma Web API (sem Views Razor), o padrão MVC está presente da seguinte forma:

* **Model**: entidade de domínio `Personagem` + regras de validação
* **Controller**: `PersonagensController` orquestra requests/responses HTTP
* **View**: substituída pela serialização JSON de respostas da API

Responsabilidades:

* Controller recebe requisição, valida entrada e decide status HTTP
* Model descreve estrutura e regras de negócio básicas
* DbContext abstrai acesso ao banco

## Design patterns presentes

### 1. Dependency Injection (DI)

`AppDbContext` é injetado no `PersonagensController` via construtor. Isso desacopla criação de dependências da lógica da API.

### 2. Repository implícito do EF Core

O `DbSet<T>` funciona como uma implementação de repositório para operações CRUD (`Add`, `FindAsync`, `ToListAsync`, `Remove`).

### 3. Unit of Work implícito do EF Core

`AppDbContext` agrupa operações e confirma mudanças com `SaveChangesAsync()` em uma unidade transacional.

### 4. Convention over Configuration

O EF Core usa convenções para mapear entidade e tabela, reduzindo configuração explícita.

## Conexão com banco de dados

Arquivo `appsettings.json`:

```json
"ConnectionStrings": {
  "AppDbConnectionString": "server=localhost; database=BreakingBad; User=USER;Password=PASSWORD;"
}
```

### Boas práticas recomendadas

* Não versionar senha real no repositório
* Usar `dotnet user-secrets` no ambiente local
* Em produção, usar variável de ambiente/secret manager

Exemplo com variável de ambiente (Windows PowerShell):

```powershell
$env:ConnectionStrings__AppDbConnectionString="server=localhost;database=BreakingBad;user=...;password=...;"
```

## Endpoints disponíveis

Base route: `api/personagens`

* `POST /api/personagens` cria personagem
* `GET /api/personagens` lista todos
* `GET /api/personagens/{id}` busca por id
* `PUT /api/personagens/{id}` atualiza por id
* `DELETE /api/personagens/{id}` remove por id

### Exemplo de payload

```json
{
  "nome": "Walter White",
  "tipo": "Professor/Químico"
}
```

## Status codes implementados

* `200 OK` em buscas/listagens e deleção
* `201 Created` em criação (e também no update atual)
* `400 BadRequest` quando `ModelState` é inválido
* `404 NotFound` quando id não existe

## Como executar localmente

Pré-requisitos:

* .NET SDK 8
* MySQL em execução
* Banco `BreakingBad` criado

Passos:

### 1. Restaurar pacotes

```bash
dotnet restore
```

### 2. Aplicar migrações

```bash
dotnet ef database update
```

### 3. Executar API

```bash
dotnet run
```

### 4. Abrir Swagger

* `http://localhost:5098/swagger`
* ou `https://localhost:7186/swagger` (quando perfil HTTPS estiver ativo)

## Troubleshooting

### Swagger retorna 404

Causas comuns:

* Abrir `/` em vez de `/swagger`
* Rodando fora de `Development`
* Porta diferente da configurada no profile atual

No `launchSettings.json`:

* `applicationUrl` deve conter apenas host/porta
* `launchUrl` pode ser `swagger`

Exemplo correto:

```json
"applicationUrl": "http://localhost:5098",
"launchUrl": "swagger"
```




