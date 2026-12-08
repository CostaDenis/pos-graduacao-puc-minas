# Camadas

Exemplo bem simples de **arquitetura em camadas** em .NET: uma API de conta bancária (abrir conta, depositar, sacar).

Cada camada é um projeto separado. Assim, as referências entre os projetos garantem quem pode chamar quem: o compilador não deixa uma camada usar outra que ela não referencia.

## Estrutura

```
src/
├── Camadas.Apresentacao    -> API HTTP (endpoints)
├── Camadas.Aplicacao       -> casos de uso (ContaService) e DTOs
├── Camadas.Dominio         -> entidade Conta, regras de negócio e o contrato IContaRepositorio
└── Camadas.Infraestrutura  -> implementação do repositório (em memória)
```

| Camada | Responsabilidade | Depende de |
|---|---|---|
| **Apresentação** | Traduz HTTP para chamadas da aplicação e o resultado para respostas HTTP | Aplicação (e Infraestrutura só para registrar a injeção de dependência) |
| **Aplicação** | Coordena os casos de uso: busca, pede ao domínio para agir e salva | Domínio |
| **Domínio** | Regras de negócio e invariantes (o saldo nunca fica negativo) | Ninguém |
| **Infraestrutura** | Persistência. Implementa a interface definida no domínio | Domínio |

## Pontos para observar

- **Invariante no domínio**: a regra de que o saldo não pode ficar negativo está em `Conta.Sacar`, e não no controller nem no service.
- **Princípio aberto-fechado**: o domínio define `IContaRepositorio`. Para trocar o armazenamento em memória por Postgres, basta criar outra implementação e mudar uma linha no `Program.cs`.
- **DTO**: a apresentação recebe um `ContaDto`, e a entidade `Conta` não sai da aplicação.
- **Sumidouro**: o `ContaService.Listar()` só repassa a chamada para o repositório. Um service cheio de métodos assim é sinal do anti-padrão sumidouro.

## Como rodar

```bash
cd src/Camadas.Apresentacao
dotnet run
```

A API sobe em `http://localhost:5037`. O arquivo [Camadas.Apresentacao.http](src/Camadas.Apresentacao/Camadas.Apresentacao.http) tem requisições prontas, que dá para executar no VS Code com a extensão REST Client.
