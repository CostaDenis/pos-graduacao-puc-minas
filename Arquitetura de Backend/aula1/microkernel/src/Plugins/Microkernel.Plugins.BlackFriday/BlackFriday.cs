using Microkernel.Contratos;

namespace Microkernel.Plugins.BlackFriday;

// PLUGIN "guloso": tenta dar 20% para todo mundo.
// Somado aos outros descontos, pode passar do limite, e o núcleo
// protege a invariante limitando o total a 30%. O plugin não consegue
// furar essa regra, porque ela mora no núcleo e não no plugin.
public class BlackFriday : IPluginDesconto
{
    public string Nome => "Black Friday";

    public decimal CalcularPercentual(Pedido pedido) => 20m;
}
