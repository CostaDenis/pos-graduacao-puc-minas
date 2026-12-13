# Rest

Exemplo bem simples de **API REST** em .NET: um CRUD de livros, com os dados em memória.

## Estrutura

```
src/
└── Rest
    ├── Program.cs  -> endpoints
    ├── Livro.cs    -> o recurso e os contratos de entrada
    └── Rest.http   -> requisições prontas
```

## Endpoints

| Método | URI | Intenção | Sucesso | Erros |
|---|---|---|---|---|
| GET | `/livros` | listar livros | 200 | - |
| GET | `/livros/{id}` | consultar um livro | 200 ou 304 | 404 |
| POST | `/livros` | criar livro | 201 | 400 |
| PUT | `/livros/{id}` | atualizar ao todo | 200 | 400, 404 |
| PATCH | `/livros/{id}` | atualizar parcialmente | 200 | 400, 404 |
| DELETE | `/livros/{id}` | excluir livro | 204 | 404 |

## Pontos para observar

- **Recurso na URI, intenção no verbo**: a URI é sempre `/livros`, e o que muda é o método HTTP.
- **PUT x PATCH**: o PUT substitui o livro inteiro, então faltar um campo dá 400. O PATCH altera só os campos enviados.
- **Idempotência**: repetir o mesmo PUT deixa o livro no mesmo estado. Repetir o mesmo POST cria outro livro.
- **Location**: a resposta do POST aponta para o livro criado.
- **ETag**: o GET de um livro devolve uma ETag. Se o cliente a reenviar em `If-None-Match` e o livro não tiver mudado, a resposta é 304, sem corpo.
- **Content-Type**: as respostas com livros usam `application/json`, e os erros de validação usam `application/problem+json`.

## Como rodar

```bash
cd src/Rest
dotnet run
```

A API sobe em `http://localhost:5210`. O arquivo [Rest.http](src/Rest/Rest.http) tem requisições prontas, que dá para executar no VS Code com a extensão REST Client.
