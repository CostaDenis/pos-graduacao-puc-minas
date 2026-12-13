# LivrosGraphQL

Exemplo bem simples de **GraphQL** em .NET, com a biblioteca [Hot Chocolate](https://chillicream.com/docs/hotchocolate). Usa o domínio de livros dos exemplos [Rest](../rest/README.md) e [LivrosGrpc](../grpc/README.md), mas aqui o autor é um tipo separado, para mostrar dados relacionados.

## Estrutura

```
src/
└── LivrosGraphQL
    ├── Program.cs          -> configuração e o endpoint /graphql
    ├── Query.cs            -> leituras
    ├── Mutation.cs         -> escritas
    ├── LivroResolvers.cs   -> o campo "autor" do livro e o DataLoader
    ├── Dados.cs            -> autores e livros em memória
    └── LivrosGraphQL.http  -> requisições prontas
```

## Operações

| Operação | Tipo | O que faz |
|---|---|---|
| `livros` | query | lista os livros |
| `livro(id)` | query | consulta um livro (`null` se não existir) |
| `criarLivro(input)` | mutation | cria um livro |

## A ideia principal

O cliente escolhe os campos, e a resposta tem o mesmo formato da query:

```graphql
{
  livros {
    titulo
    autor { nome }
  }
}
```

```json
{
  "data": {
    "livros": [
      { "titulo": "Clean Code", "autor": { "nome": "Robert C. Martin" } }
    ]
  }
}
```

Em uma API REST, a mesma tela poderia precisar de uma chamada para os livros e outras para os autores, ou receber campos que não usa.

## REST x gRPC x GraphQL

| | REST | gRPC | GraphQL |
|---|---|---|---|
| Pensa em | recursos | operações | campos de um schema |
| Endereço | uma URI por recurso | um método por operação | um endpoint (`/graphql`) |
| Quem define o formato da resposta | servidor | contrato `.proto` | cliente, dentro do schema |
| Contrato | opcional (ex: OpenAPI) | obrigatório (`.proto`) | obrigatório (schema) |
| Erros | status HTTP | status próprios | campo `errors` no corpo |

## Pontos para observar

- **Resolver**: é o método que busca o valor de um campo. O de `autor` só executa se o cliente pedir esse campo.
- **Problema N+1**: o resolver de `autor` roda uma vez por livro. O **DataLoader** junta os ids e faz uma busca só. Os logs `BANCO:` no console mostram quantas buscas cada query fez.
- **Erros com HTTP 200**: uma regra de negócio violada volta com status 200 e o erro em `errors`. Já uma query inválida, com um campo que não existe, volta com 400.
- **Custo**: como o cliente monta a query, ele pode pedir algo caro demais. O Hot Chocolate calcula um custo por campo (o `@cost` que aparece no schema), que serve para limitar isso.
- **Cache**: as consultas aqui são POST para a mesma URL, então o cache HTTP por URL, comum no REST, não ajuda.

## Como rodar

```bash
cd src/LivrosGraphQL
dotnet run
```

A API sobe em `http://localhost:5212/graphql`. Abrir esse endereço no navegador mostra o Nitro, uma IDE para escrever queries e explorar o schema. O arquivo [LivrosGraphQL.http](src/LivrosGraphQL/LivrosGraphQL.http) também tem requisições prontas, que dá para executar no VS Code com a extensão REST Client.
