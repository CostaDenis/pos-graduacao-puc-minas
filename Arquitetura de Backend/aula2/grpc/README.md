# LivrosGrpc

Exemplo bem simples de **gRPC** em .NET: um servidor de livros e um cliente de console. Usa o mesmo domínio do exemplo [Rest](../rest/README.md), para dar para comparar os dois.

## Estrutura

```
protos/
└── livros.proto         -> o contrato, usado pelos dois projetos
src/
├── LivrosGrpc.Servidor  -> implementa as operações (LivrosService)
└── LivrosGrpc.Cliente   -> console que chama o servidor
```

## Operações

| Operação | Tipo | Erros |
|---|---|---|
| `ObterLivro` | unária (uma requisição, uma resposta) | `NotFound` |
| `CriarLivro` | unária | `InvalidArgument` |
| `ListarLivros` | server streaming (uma requisição, várias respostas) | - |

## REST x gRPC

| | REST | gRPC |
|---|---|---|
| Pensa em | recursos (`GET /livros/1`) | operações (`ObterLivro`) |
| Contrato | opcional (ex: OpenAPI) | obrigatório (`.proto`) |
| Formato dos dados | geralmente JSON (texto) | Protobuf (binário) |
| Transporte | qualquer versão do HTTP | HTTP/2 |
| Erros | status HTTP (404, 400) | status próprios (`NotFound`, `InvalidArgument`) |
| Cliente | monta a requisição HTTP | usa o código gerado |
| No navegador | funciona direto | precisa de gRPC-Web |

## Pontos para observar

- **Contrato primeiro**: tudo começa no `livros.proto`. As classes `Livro`, `LivrosBase` e `LivrosClient` são geradas na compilação e não ficam no repositório (estão em `obj/`).
- **Parece uma chamada local**: o cliente chama `cliente.ObterLivroAsync(...)`, mas continua sendo uma chamada de rede, que pode falhar ou demorar.
- **Streaming**: em `ListarLivros`, os livros chegam um a um na mesma chamada. A pausa de 500 ms no servidor existe só para dar para ver isso.
- **Números dos campos**: são eles que identificam os campos na mensagem binária. Mudar um número quebra quem já usa o contrato.

## Como rodar

São dois terminais, a partir desta pasta. Primeiro o servidor:

```bash
dotnet run --project src/LivrosGrpc.Servidor
```

Depois o cliente:

```bash
dotnet run --project src/LivrosGrpc.Cliente
```

O servidor sobe em `http://localhost:5211`. Abrir esse endereço no navegador não funciona, porque o servidor só aceita HTTP/2 sem TLS, que os navegadores não suportam.
