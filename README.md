# Library Catalog API

Uma API RESTful moderna e leve para gerenciamento de um catálogo de livros.

O projeto foi desenvolvido com **C#**, **.NET 8** e **Minimal APIs**, com foco em simplicidade, organização e alto desempenho no acesso aos dados utilizando **Dapper** e **SQLite**.

---

## Tecnologias e Arquitetura

- **C# 12 / .NET 8**  
  Framework principal da aplicação, utilizando a abordagem de Minimal APIs.

- **Dapper**  
  Micro-ORM utilizado para execução de comandos e consultas SQL com alto desempenho.

- **SQLite**  
  Banco de dados relacional embutido, simples de configurar e sem necessidade de infraestrutura adicional.

- **Swagger / OpenAPI**  
  Documentação interativa para visualização e teste dos endpoints da API.

- **Repository Pattern**  
  Abstração da camada de acesso a dados, facilitando a manutenção e a organização do código.

- **DTOs — Data Transfer Objects**  
  Separação entre os modelos persistidos no banco de dados e os dados recebidos ou retornados pela API.

- **CORS configurado**  
  A API está preparada para ser consumida por aplicações front-end desenvolvidas com React, Vue, Angular ou outras tecnologias.

---

##  Funcionalidades

- [x] Listar todos os livros do catálogo
- [x] Buscar um livro pelo ID
- [x] Cadastrar um novo livro
- [x] Atualizar os dados de um livro existente
- [x] Excluir um livro do catálogo

---

##  Modelo de Dados

Cada livro cadastrado no sistema possui as seguintes informações:

| Propriedade | Tipo | Descrição |
|---|---|---|
| `Id` | `int` | Identificador único e autoincrementável |
| `Title` | `string` | Título do livro |
| `Author` | `string` | Autor do livro |
| `PublicationYear` | `int` | Ano de publicação |
| `Synopsis` | `string` | Sinopse do livro |
| `ImageUrl` | `string` | URL da imagem de capa |
| `PageCount` | `int` | Número de páginas |

---

##  Endpoints da API

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/books` | Retorna todos os livros cadastrados |
| `GET` | `/books/{id}` | Retorna os detalhes de um livro pelo ID |
| `POST` | `/books` | Cadastra um novo livro utilizando `BookInputDTO` |
| `PUT` | `/books/{id}` | Atualiza um livro existente utilizando `BookInputDTO` |
| `DELETE` | `/books/{id}` | Exclui um livro do catálogo |

---

##  Exemplo de Payload

Payload utilizado nas requisições de criação e atualização de livros:

### `POST /books`

### `PUT /books/{id}`

```json
{
  "title": "Duna",
  "author": "Frank Herbert",
  "publicationYear": 1965,
  "synopsis": "Paul Atreides deve viajar para o planeta mais perigoso do universo para garantir o futuro de sua família e de seu povo.",
  "imageUrl": "https://images.unsplash.com/photo-1544947950-fa07a98d237f?q=80&w=400&auto=format&fit=crop",
  "pageCount": 680
}
```

---

##  Como Executar o Projeto Localmente

### Pré-requisitos

Antes de iniciar, certifique-se de possuir as seguintes ferramentas instaladas:

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Git](https://git-scm.com/)
- Visual Studio 2022, Visual Studio Code ou outro editor compatível com .NET

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/LibraryCatalogDapper.git
```

### 2. Acesse a pasta do projeto

```bash
cd LibraryCatalogDapper
```

### 3. Restaure as dependências

```bash
dotnet restore
```

### 4. Execute a aplicação

```bash
dotnet run
```

O banco de dados `library.db` e a tabela de livros serão criados automaticamente na primeira execução da aplicação.

---

##  Documentação com Swagger

Após executar o projeto, acesse a documentação interativa pelo endereço exibido no terminal.

Normalmente, o Swagger estará disponível em um dos seguintes endereços:

```text
http://localhost:<porta>/swagger
```

ou:

```text
https://localhost:<porta>/swagger
```

Por meio do Swagger, é possível visualizar e testar todos os endpoints disponíveis na API.

---

##  Integração com Front-end

A API possui uma política de CORS chamada `AllowApp`, configurada para permitir requisições de qualquer origem:

```csharp
AllowAnyOrigin()
AllowAnyHeader()
AllowAnyMethod()
```

Com isso, a API pode ser integrada a aplicações front-end e Single Page Applications desenvolvidas com tecnologias como:

- React
- Vue
- Angular
- Nuxt
- Next.js

> Para ambientes de produção, recomenda-se restringir o CORS apenas aos domínios autorizados.

---

##  Estrutura do Projeto

```text
LibraryCatalogDapper/
├── Data/
├── DTOs/
├── Models/
├── Repositories/
├── Program.cs
├── appsettings.json
└── LibraryCatalogDapper.csproj
```

> A estrutura pode variar de acordo com a organização atual do projeto.

---

##  Licença

Este projeto foi desenvolvido para fins de estudo e aprendizado.

Sinta-se à vontade para utilizar, modificar e compartilhar.
````
