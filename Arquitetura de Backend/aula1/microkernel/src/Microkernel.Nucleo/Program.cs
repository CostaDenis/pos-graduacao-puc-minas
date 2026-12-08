using System.Globalization;
using Microkernel.Contratos;
using Microkernel.Nucleo;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

// 1. O núcleo sobe e descobre os plugins instalados.
var pastaPlugins = Path.Combine(AppContext.BaseDirectory, "plugins");
var plugins = CarregadorDePlugins.Carregar(pastaPlugins);

Console.WriteLine($"Plugins carregados ({plugins.Count}):");
foreach (var plugin in plugins)
    Console.WriteLine($"  + {plugin.Nome}");
if (plugins.Count == 0)
    Console.WriteLine("  (nenhum: o núcleo funciona sozinho, só sem descontos)");

// 2. O núcleo processa os pedidos usando os plugins que encontrou.
var calculadora = new CalculadoraDePreco(plugins);

Pedido[] pedidos =
[
    new("Ana", 100m),
    new("Bruno", 600m),
    new("Denis", 800m, Cupom: "PUC10"),
];

foreach (var pedido in pedidos)
{
    var r = calculadora.Calcular(pedido);

    var cupom = pedido.Cupom is null ? "" : $" (cupom {pedido.Cupom})";
    Console.WriteLine($"\nPedido de {pedido.Cliente}: {pedido.Valor:C}{cupom}");

    foreach (var (nome, percentual) in r.Aplicados)
        Console.WriteLine($"  - {nome}: {percentual}%");
    foreach (var aviso in r.Avisos)
        Console.WriteLine($"  ! {aviso}");

    Console.WriteLine($"  Total: {r.ValorFinal:C} ({r.DescontoTotal}% de desconto)");
}
