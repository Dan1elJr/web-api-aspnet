# web-api-aspnet

## Descrição da solução

O MeuTodo é uma API REST para cadastrar, consultar, editar o título e excluir tarefas. Cada tarefa tem um identificador, um título, um indicador de conclusão e uma data de criação. A API cria as tarefas como pendentes (`done: false`).

## Tecnologias utilizadas

- **C# e .NET 10** para desenvolver e executar a aplicação.
- **ASP.NET Core** para receber requisições e definir as rotas HTTP.
- **Entity Framework Core 10** para consultar, gravar e aplicar migrações no banco de dados.
- **SQLite** para armazenar as tarefas no arquivo local `app.db`.
- **Swagger UI (Swashbuckle)** para consultar a especificação OpenAPI e testar as rotas pelo navegador.

## Como executar o projeto

1. Instale o Git e o SDK do .NET 10. Use `dotnet --version` para conferir a versão do SDK.
2. Clone o repositório e abra a pasta do projeto. Se já tiver uma cópia, abra o terminal na pasta que contém `MeuTodo.csproj`.

   ```bash
   git clone https://github.com/Dan1elJr/web-api-aspnet.git
   cd web-api-aspnet
   ```

3. Restaure os pacotes e inicie a API com o perfil `http`. O repositório inclui o arquivo `app.db` com as migrações aplicadas.

   ```bash
   dotnet restore
   dotnet run --launch-profile http
   ```

4. Com a aplicação em execução, abra o Swagger UI. O perfil `http` usa o ambiente de desenvolvimento, no qual o Swagger fica disponível. [Abrir Swagger UI](http://localhost:5103/swagger/index.html)

### Criar ou atualizar o banco local

Se o arquivo `app.db` estiver ausente ou precisar receber uma migração, execute os comandos abaixo na pasta do projeto. Instale o `dotnet-ef` apenas se ainda precisar da ferramenta.

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef database update
```

## Referência da API

O endereço local é `http://localhost:5103`. Substitua `{id}` pelo número da tarefa, como em `/v1/todos/1`. Para importar as rotas em outra ferramenta, use o documento OpenAPI gerado pela aplicação. [Abrir OpenAPI JSON](http://localhost:5103/swagger/v1/swagger.json)

| Método | Rota | Operação | Resposta de sucesso | Erros do cliente |
| --- | --- | --- | --- | --- |
| `GET` | `/v1/todos` | Lista as tarefas. | `200 OK` com um array JSON. | |
| `GET` | `/v1/todos/{id}` | Busca uma tarefa pelo ID. | `200 OK` com a tarefa. | `400` para ID inválido, `404` para tarefa inexistente. |
| `POST` | `/v1/todos` | Cadastra uma tarefa. | `201 Created` com a tarefa e o cabeçalho `Location`. | `400` para dados inválidos. |
| `PUT` | `/v1/todos/{id}` | Atualiza o título. | `200 OK` com a tarefa atualizada. | `400` para dados inválidos, `404` para tarefa inexistente. |
| `DELETE` | `/v1/todos/{id}` | Exclui uma tarefa. | `200 OK` com o corpo vazio. | `400` para ID inválido ou tarefa inexistente. |

As requisições `POST` e `PUT` usam `Content-Type: application/json` e exigem um `title` com texto. Títulos ausentes, vazios ou compostos apenas por espaços recebem `400 Bad Request`. As requisições `GET` e `DELETE` são enviadas sem corpo.

## Exemplos JSON no Swagger

No Swagger UI, expanda a rota, clique em **Try it out**, preencha os campos e clique em **Execute**. As respostas abaixo foram capturadas em uma base de teste. Use o `id` devolvido pelo seu cadastro nas próximas etapas. A data e o `traceId` variam a cada execução.

### 1. Cadastrar uma tarefa com `POST /v1/todos`

Cole este JSON no corpo da requisição.

```json
{
  "title": "Conferir estoque"
}
```

A resposta `201 Created` inclui o cabeçalho `Location: v1/todos/1` e a tarefa.

```json
{
  "id": 1,
  "title": "Conferir estoque",
  "done": false,
  "createdAt": "2026-12-08T20:57:14.5751927-04:00"
}
```

### 2. Listar tarefas com `GET /v1/todos`

A resposta é `200 OK` com um array. Se o banco estiver vazio, o corpo será `[]`.

```json
[
  {
    "id": 1,
    "title": "Conferir estoque",
    "done": false,
    "createdAt": "2026-12-08T20:57:14.5751927"
  }
]
```

### 3. Consultar uma tarefa com `GET /v1/todos/{id}`

Informe o ID do cadastro no campo `id`. A resposta `200 OK` traz um único objeto. Na leitura do SQLite, `createdAt` é serializado sem o deslocamento de fuso horário.

```json
{
  "id": 1,
  "title": "Conferir estoque",
  "done": false,
  "createdAt": "2026-12-08T20:57:14.5751927"
}
```

### 4. Atualizar o título com `PUT /v1/todos/{id}`

Informe o ID no campo `id` e envie o novo título no corpo.

```json
{
  "title": "Conferir estoque da loja"
}
```

A resposta `200 OK` traz a tarefa com o título atualizado.

```json
{
  "id": 1,
  "title": "Conferir estoque da loja",
  "done": false,
  "createdAt": "2026-12-08T20:57:14.5751927"
}
```

### 5. Excluir uma tarefa com `DELETE /v1/todos/{id}`

Informe o ID no campo `id`. A exclusão retorna `200 OK` com o corpo vazio. Consulte o mesmo ID em `GET /v1/todos/{id}` para conferir a resposta `404 Not Found`.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "traceId": "00-7c4f964d6460aaafff0c65bf2f7b8c5c-3d0355cf47d6279b-00"
}
```

### 6. Testar a validação do título

Envie `{}` no corpo de `POST /v1/todos` para receber `400 Bad Request`.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": [
      "The Title field is required."
    ]
  },
  "traceId": "00-f7c33d79c88a38bc762731650768de7c-a5bcc15e13912f9c-00"
}
```

## Modelo de dados

A entidade `Todo` é persistida na tabela `Tarefas` do SQLite. Cada linha guarda uma tarefa identificada pela chave primária `Id`.

```mermaid
erDiagram
    Tarefas {
        int Id PK
        string Title
        bool Done
        DateTime CreatedAt
    }
```

| Coluna no SQLite | Campo no JSON | O que representa |
| --- | --- | --- |
| `Id` | `id` | Identificador numérico gerado pelo banco. |
| `Title` | `title` | Título obrigatório nas requisições de cadastro e edição. |
| `Done` | `done` | Indicador de conclusão. O valor inicial é `false` e a edição altera apenas o título. |
| `CreatedAt` | `createdAt` | Data e hora locais do servidor no momento do cadastro. |

## Estrutura do projeto

### Fluxo de uma requisição

```mermaid
flowchart TD
    Cliente["Cliente HTTP"] --> Controlador["TodoController"]
    Controlador --> Contexto["AppDbContext · Entity Framework Core"]
    Contexto --> Banco[("SQLite · app.db")]
```

Em `GET /v1/todos/1`, o controlador recebe o ID da URL, consulta a tarefa pelo `AppDbContext` e devolve o objeto em JSON ou o código `404 Not Found`.

### Pastas e arquivos

| Pasta ou arquivo | Responsabilidade |
| --- | --- |
| [Controllers/TodoController.cs](Controllers/TodoController.cs) | Define as rotas e executa as operações de cadastro, consulta, edição e exclusão. |
| [Data/AppDbContext.cs](Data/AppDbContext.cs) | Configura a conexão SQLite e expõe as tarefas ao Entity Framework Core. |
| [Models/Todo.cs](Models/Todo.cs) | Define a entidade `Todo` e o mapeamento para a tabela `Tarefas`. |
| [ViewModels/CreateTodoViewModel.cs](ViewModels/CreateTodoViewModel.cs) | Define o corpo das requisições de cadastro e edição e valida o título. |
| [Migrations/](Migrations/) | Contém o histórico das alterações no esquema SQLite. |
| [Program.cs](Program.cs) | Registra os controladores e o contexto de dados, mapeia as rotas e habilita o Swagger em desenvolvimento. |
| [Properties/launchSettings.json](Properties/launchSettings.json) | Define os perfis de execução local e suas portas. |

## Decisões técnicas

- O controlador recebe `AppDbContext` por injeção de dependência. As duas rotas de consulta usam `AsNoTracking()` porque só leem os dados.
- O cadastro e a edição recebem `CreateTodoViewModel`, que expõe `title` no corpo da requisição. A aplicação inicializa `done` e `createdAt` no cadastro.
- O SQLite mantém os dados em `app.db`, e as migrações do Entity Framework Core registram a criação da tabela e a inclusão de `CreatedAt`.
