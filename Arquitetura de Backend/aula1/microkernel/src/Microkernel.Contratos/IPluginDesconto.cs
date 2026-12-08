namespace Microkernel.Contratos;

// CONTRATO DE PLUGIN: a única coisa que núcleo e plugins compartilham.
// O plugin só responde "quanto de desconto eu daria para este pedido?".
// Ele NÃO calcula o preço final nem mexe nas regras do núcleo.
public interface IPluginDesconto
{
    string Nome { get; }

    // Percentual de desconto (ex.: 10 = 10%). Retorna 0 se não se aplica.
    decimal CalcularPercentual(Pedido pedido);
}

public record Pedido(string Cliente, decimal Valor, string? Cupom = null);
