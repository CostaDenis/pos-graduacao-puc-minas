using Microkernel.Contratos;

namespace Microkernel.Plugins.DescontoPorValor;

// PLUGIN: 5% de desconto em compras a partir de R$ 500.
public class DescontoPorValor : IPluginDesconto
{
    public string Nome => "Compra acima de R$ 500";

    public decimal CalcularPercentual(Pedido pedido) => pedido.Valor >= 500m ? 5m : 0m;
}
