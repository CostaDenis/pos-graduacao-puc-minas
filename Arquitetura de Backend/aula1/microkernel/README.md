# Microkernel

Exemplo bem simples de **microkernel** (arquitetura de plugins) em .NET: um núcleo que calcula o preço final de pedidos e **plugins de desconto** que são descobertos enquanto o programa roda.

O núcleo **não referencia nenhum plugin**. Ao iniciar, ele procura DLLs na pasta `plugins/` e carrega o que encontrar. Para instalar ou desinstalar uma promoção, basta colocar ou tirar uma DLL da pasta, sem recompilar o núcleo.

## Estrutura

```
src/
├── Microkernel.Contratos        -> contrato de plugin (IPluginDesconto) e Pedido
├── Microkernel.Nucleo           -> o núcleo: carrega plugins e garante as invariantes
└── Plugins/
    ├── Microkernel.Plugins.Cupom             -> 10% com o cupom PUC10
    ├── Microkernel.Plugins.DescontoPorValor  -> 5% em compras a partir de R$ 500
    └── Microkernel.Plugins.BlackFriday       -> 20% para todo mundo (plugin "guloso")
```

```
          Nucleo ──► Contratos ◄── Plugins
             │                        │
             └── carrega DLLs de ◄────┘ (pasta plugins/, enquanto o programa roda)
```

O [Directory.Build.targets](src/Plugins/Directory.Build.targets) faz cada plugin, ao compilar, copiar a própria DLL para a pasta `plugins/` do núcleo.

## Pontos para observar

- **Invariantes no núcleo**: a [CalculadoraDePreco](src/Microkernel.Nucleo/CalculadoraDePreco.cs) garante que o desconto total nunca passa de 30%, e ignora plugins que retornam valores inválidos ou que lançam exceção. Os plugins só **sugerem** um percentual, e quem decide o preço é o núcleo.
- **Variações por contrato de plugin**: cada promoção é um plugin que implementa [IPluginDesconto](src/Microkernel.Contratos/IPluginDesconto.cs), e o contrato é a única coisa que núcleo e plugins compartilham.
- **Entram e saem isoladamente**: apagar `plugins/Microkernel.Plugins.BlackFriday.dll` desliga a promoção na próxima execução, sem compilar nada.
- **Plugin que tenta furar a regra**: a Black Friday, somada ao cupom e ao desconto por valor, chegaria a 35%. O núcleo limita a 30%.
- **Anti-padrão "core creep"**: seria colocar regras de promoções específicas (`if cupom == "PUC10"`) dentro do núcleo. Com o tempo, o núcleo incha e deixa de ser "micro".

## Como rodar

Na primeira vez, compile a **solução inteira**, para que os plugins sejam copiados para a pasta `plugins/`:

```bash
dotnet build
dotnet run --project src/Microkernel.Nucleo
```

Saída esperada:

```
Plugins carregados (3):
  + Black Friday
  + Cupom PUC10
  + Compra acima de R$ 500

Pedido de Ana: R$ 100,00
  - Black Friday: 20%
  Total: R$ 80,00 (20% de desconto)

Pedido de Bruno: R$ 600,00
  - Black Friday: 20%
  - Compra acima de R$ 500: 5%
  Total: R$ 450,00 (25% de desconto)

Pedido de Denis: R$ 800,00 (cupom PUC10)
  - Black Friday: 20%
  - Cupom PUC10: 10%
  - Compra acima de R$ 500: 5%
  ! desconto de 35% limitado a 30% pelo núcleo
  Total: R$ 560,00 (30% de desconto)
```

### Teste: remover um plugin sem recompilar

Apague (ou mova) a DLL da Black Friday e rode de novo:

```bash
rm src/Microkernel.Nucleo/bin/Debug/net10.0/plugins/Microkernel.Plugins.BlackFriday.dll
dotnet run --project src/Microkernel.Nucleo
```

Agora aparecem só 2 plugins, e o pedido de Denis fica com 15% de desconto (R$ 680,00). Para trazer a promoção de volta, rode `dotnet build` de novo.
