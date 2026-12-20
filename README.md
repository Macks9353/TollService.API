# TollService.API

API REST desenvolvida em C# e ASP.NET Core para gerenciamento de veículos.

## Tecnologias utilizadas

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI

## Funcionalidades

- Cadastro de veículos.
- Listagem de veículos.
- Busca de veículo por ID.
- Atualização de veículos.
- Exclusão de veículos.
- Validação de dados.
- Prevenção de placas duplicadas.
- Persistência de dados com SQLite.
- Tratamento de erros utilizando ProblemDetails.

## Endpoints

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/Health` | Verifica o funcionamento da API |
| POST | `/api/Vehicle` | Cadastra um veículo |
| GET | `/api/Vehicle` | Lista todos os veículos |
| GET | `/api/Vehicle/{id}` | Busca veículo por ID |
| PUT | `/api/Vehicle/{id}` | Atualiza um veículo |
| DELETE | `/api/Vehicle/{id}` | Exclui um veículo |

## Como executar

Clone o repositório:

```bash
git clone URL_DO_REPOSITORIO
```

Entre na pasta do projeto:

```bash
cd TollService.API
```

Restaure as dependências:

```bash
dotnet restore
```

Aplique as migrações do banco de dados:

```bash
dotnet ef database update
```

Execute a aplicação:

```bash
dotnet run
```

A documentação da API pode ser acessada pelo Swagger.

## Objetivo

Projeto desenvolvido para demonstrar conhecimentos em desenvolvimento de APIs REST com C#, ASP.NET Core, Entity Framework Core e banco de dados SQLite.
