# ChatWebSocket

Exemplo bem simples de **WebSocket** em .NET: uma sala de chat com uma página HTML como cliente. Usa o WebSocket puro do ASP.NET Core e do navegador, sem bibliotecas.

## Estrutura

```
src/
└── ChatWebSocket
    ├── Program.cs          -> configuração e o endpoint /chat
    ├── Conexao.cs          -> cuida de um cliente: receber e enviar
    ├── Sala.cs             -> quem está conectado, histórico e distribuição
    └── wwwroot/index.html  -> a página de chat e a reconexão
```

## Como funciona

1. O navegador faz um `GET /chat` pedindo para trocar de protocolo.
2. O servidor responde `101 Switching Protocols`, e a conexão passa a ser um WebSocket.
3. A partir daí, os dois lados enviam mensagens quando quiserem, até um deles encerrar.

O cliente envia só o texto. O servidor envia JSON:

```json
{ "numero": 1, "autor": "Pessoa 264", "texto": "oi" }
```

## Cuidados que o exemplo mostra

| Cuidado | Problema | Solução no exemplo |
|---|---|---|
| **Reconexão** | a conexão cai e o WebSocket não volta sozinho | a página tenta de novo, esperando cada vez mais, e informa a última mensagem que recebeu. O servidor envia as que faltaram |
| **Ordenação** | duas pessoas enviam ao mesmo tempo | o servidor numera as mensagens, e todos recebem na mesma ordem |
| **Pressão de consumo** | um cliente lento não acompanha o ritmo | cada cliente tem uma fila com limite. Se ela encher, ele perde as mais antigas, sem travar os outros |

## Pontos para observar

- **Bidirecional**: em `Conexao.cs`, receber e enviar rodam ao mesmo tempo. O servidor não espera uma requisição para enviar.
- **Conexão com estado**: o servidor precisa lembrar quem está conectado. Com mais de um servidor, seria necessário algo entre eles (ex: Redis) para a mensagem chegar a todos.
- **Formato por nossa conta**: o WebSocket só transporta texto ou bytes. Não há verbos, status nem um contrato pronto, como no REST, no gRPC e no GraphQL.
- **Segurança**: o CORS não vale para WebSocket, por isso o servidor confere a origem (`AllowedOrigins`). O exemplo não tem login: o nome vem na URL, e qualquer um pode usar qualquer nome.
- **Limite do histórico**: o servidor guarda só as últimas 50 mensagens. Quem ficar fora por mais tempo que isso vê o aviso de mensagens perdidas.

## Como rodar

```bash
cd src/ChatWebSocket
dotnet run
```

Abra `http://localhost:5213` em **duas abas** e converse entre elas. Depois, experimente:

1. **Queda do cliente**: clique em "Simular queda" em uma aba e envie mensagens pela outra. Ao reconectar, a primeira aba recebe o que perdeu.
2. **Queda do servidor**: pare o servidor e veja as tentativas de reconexão. Ao iniciar de novo, as abas voltam sozinhas. O histórico e a numeração recomeçam, porque ficam em memória.

Na produção, use `wss://` (WebSocket com TLS). Em .NET, o [SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction) já traz pronta boa parte do que foi feito à mão aqui, como a reconexão e o envio para grupos.
