using Microkernel.Contratos;

namespace Microkernel.Plugins.Cupom;

// PLUGIN: 10% de desconto para quem usar o cupom PUC10.
public class CupomDesconto : IPluginDesconto
{
    public string Nome => "Cupom PUC10";

    public decimal CalcularPercentual(Pedido pedido) =>
        string.Equals(pedido.Cupom, "PUC10", StringComparison.OrdinalIgnoreCase) ? 10m : 0m;
}
