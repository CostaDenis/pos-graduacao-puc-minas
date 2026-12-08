using Microkernel.Contratos;

namespace Microkernel.Nucleo;

// O NÚCLEO: aqui ficam as INVARIANTES, regras que valem sempre,
// não importa quais plugins estejam instalados:
//   1. O desconto total nunca passa de 30%.
//   2. Um plugin com percentual inválido (negativo ou acima de 100) é ignorado.
//   3. Um plugin que lança exceção é ignorado e não derruba o sistema.
// Os plugins só SUGEREM descontos, e quem decide o preço final é o núcleo.
public class CalculadoraDePreco(IEnumerable<IPluginDesconto> plugins)
{
    public const decimal DescontoMaximo = 30m;

    public Resultado Calcular(Pedido pedido)
    {
        var aplicados = new List<(string Plugin, decimal Percentual)>();
        var avisos = new List<string>();

        foreach (var plugin in plugins)
        {
            try
            {
                var percentual = plugin.CalcularPercentual(pedido);

                if (percentual is < 0 or > 100)
                    avisos.Add($"{plugin.Nome} retornou {percentual}% e foi ignorado");
                else if (percentual > 0)
                    aplicados.Add((plugin.Nome, percentual));
            }
            catch (Exception e)
            {
                avisos.Add($"{plugin.Nome} falhou ({e.Message}) e foi ignorado");
            }
        }

        var desconto = aplicados.Sum(a => a.Percentual);
        if (desconto > DescontoMaximo)
        {
            avisos.Add($"desconto de {desconto}% limitado a {DescontoMaximo}% pelo núcleo");
            desconto = DescontoMaximo;
        }

        var valorFinal = Math.Round(pedido.Valor * (1 - desconto / 100), 2);
        return new Resultado(pedido, aplicados, avisos, desconto, valorFinal);
    }
}

public record Resultado(
    Pedido Pedido,
    List<(string Plugin, decimal Percentual)> Aplicados,
    List<string> Avisos,
    decimal DescontoTotal,
    decimal ValorFinal);
