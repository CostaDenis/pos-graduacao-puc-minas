# Monólito Modular

Exemplo bem simples de **monólito modular** em .NET: uma loja com dois módulos, **Catálogo** (produtos) e **Pedidos**.

Tudo roda em **um único processo e numa única implantação** (o Host). Por dentro, o sistema é dividido em módulos isolados, e cada um tem suas classes e seus dados.

## Estrutura

```
src/
├── MonolitoModular.Host                      -> único executável: só pluga os módulos
└── Modulos/
    ├── Catalogo/
    │   ├── MonolitoModular.Catalogo.Contratos -> interface pública (ICatalogoModulo)
    │   └── MonolitoModular.Catalogo           -> implementação interna do módulo
    └── Pedidos/
        └── MonolitoModular.Pedidos            -> módulo de pedidos
```

```
Host ──► Catalogo ──► Catalogo.Contratos ◄── Pedidos
  └──────────────────────────────────────────► Pedidos
```

Pedidos **não referencia** o projeto `MonolitoModular.Catalogo`, só os `Contratos`. Então o compilador impede Pedidos de usar a classe `Produto` ou os dados internos do Catálogo.

## Pontos para observar

- **Uma implantação**: todos os módulos sobem juntos no mesmo processo, e a comunicação entre eles é uma chamada de método, sem rede. Isso traz a simplicidade operacional e a consistência local da tabela da aula.
- **Interfaces internas**: o Catálogo expõe apenas `ICatalogoModulo` e `ProdutoInfo`. O resto das classes é `internal`.
- **Cada módulo é dono dos seus dados**: `CatalogoDados` e `PedidosDados` são `internal`. Com um banco real, seria um schema por módulo (`catalogo.*`, `pedidos.*`).
- **Anti-padrão evitado**: "módulos que leem dados internos alheios". Pedidos precisa do preço, mas **pergunta** ao Catálogo pelo contrato em vez de consultar a tabela de produtos.
- **Cópia do preço no pedido**: o pedido guarda o nome e o preço do momento da compra, então não depende do Catálogo depois de criado.
- **Caminho para microsserviços**: como a fronteira já é um contrato, se um dia a escala exigir, o Catálogo pode virar um serviço separado. Bastaria trocar a implementação de `ICatalogoModulo` por um cliente HTTP, sem mudar o módulo Pedidos.

### Diferença para o exemplo de camadas

| | Camadas | Monólito Modular |
|---|---|---|
| Divide o sistema por | Responsabilidade técnica (apresentação, aplicação, domínio, infraestrutura) | Capacidade de negócio (catálogo, pedidos) |
| Fronteira | Entre camadas | Entre módulos (cada módulo pode ter camadas por dentro) |

## Como rodar

```bash
cd src/MonolitoModular.Host
dotnet run
```

A API sobe em `http://localhost:5183`. O arquivo [MonolitoModular.Host.http](src/MonolitoModular.Host/MonolitoModular.Host.http) tem requisições prontas. O catálogo já começa com dois produtos de exemplo, Teclado e Mouse.
