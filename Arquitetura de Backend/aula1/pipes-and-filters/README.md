# Pipes and Filters

Exemplo bem simples de **pipes and filters** em .NET: um app de console que processa um arquivo de log, como um pequeno ETL.

O arquivo [logs.txt](src/PipesAndFilters/logs.txt) passa por uma sequência de filtros, e cada filtro faz uma única coisa:

```
logs.txt ─► [LeitorDeArquivo] ─► [ParserDeLog] ─► [MascaradorDeEmail] ─► [FiltroPorNivel] ─► [ImpressoraNoConsole]
             Producer             Transformer      Transformer            Tester               Consumer
                                       │
                                       └─► rejeitadas (linhas fora do formato)
```

## Estrutura

| Arquivo | Tipo | O que faz |
|---|---|---|
| [Contratos.cs](src/PipesAndFilters/Contratos.cs) | - | Interfaces `IProdutor`, `IFiltro` e `IConsumidor` (os contratos de entrada e saída) |
| [Pipeline.cs](src/PipesAndFilters/Pipeline.cs) | **Pipe** | Liga a saída de um filtro à entrada do próximo |
| `LeitorDeArquivo` | **Producer** | Lê o arquivo linha por linha |
| `ParserDeLog` | **Transformer** | Converte texto em `RegistroLog`, normaliza o nível (`error` vira `ERROR`) e rejeita linhas inválidas |
| `MascaradorDeEmail` | **Transformer** | Esconde e-mails (`joao.silva@email.com` vira `j***@email.com`) |
| `FiltroPorNivel` | **Tester** | Deixa passar só `ERROR` e `WARN` |
| `ImpressoraNoConsole` | **Consumer** | Imprime o resultado |

## Pontos para observar

- **Montagem como lego**: o pipeline é montado no [Program.cs](src/PipesAndFilters/Program.cs) com `.Pipe(...)`. Para tirar o mascaramento, trocar a ordem ou adicionar um filtro novo, basta mexer numa linha.
- **Filtros independentes**: cada filtro só conhece o tipo que recebe e o tipo que devolve, e não sabe quem vem antes ou depois.
- **Contrato de rejeição**: uma linha corrompida não derruba o fluxo. O `ParserDeLog` desvia a linha para a lista de rejeitadas e segue com as outras.
- **Streaming (throughput)**: com `IEnumerable` e `yield`, cada linha atravessa todos os filtros antes da próxima ser lida, e o arquivo nunca é carregado inteiro na memória.
- **Sem estado compartilhado**: os filtros não dividem variáveis entre si, e tudo que um filtro precisa chega pelo pipe. O anti-padrão da tabela é justamente o "estado compartilhado invisível".

## Como rodar

```bash
cd src/PipesAndFilters
dotnet run
```

Saída esperada:

```
[10:01:12] WARN  Consulta lenta: 2300ms na tabela pedidos
[10:02:30] ERROR Falha ao enviar e-mail para j***@email.com
[10:04:10] ERROR Timeout ao chamar API de pagamento
[10:05:00] WARN  Usuario m***@empresa.com.br errou a senha 3 vezes

4 registro(s) relevante(s).

1 linha(s) rejeitada(s) por formato inválido:
  - linha corrompida sem formato
```

Também dá para passar outro arquivo: `dotnet run -- caminho/do/arquivo.log`.
