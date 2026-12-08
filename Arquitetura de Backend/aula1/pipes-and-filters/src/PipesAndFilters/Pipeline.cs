namespace PipesAndFilters;

// O PIPE: liga a saída de um filtro à entrada do próximo.
// Usa IEnumerable + yield, então os itens passam UM DE CADA VEZ pelo fluxo
// (streaming), e o arquivo nunca é carregado inteiro na memória.
public class Pipeline<T>
{
    private readonly IEnumerable<T> _fluxo;

    internal Pipeline(IEnumerable<T> fluxo) => _fluxo = fluxo;

    // Encaixa mais um filtro. O tipo de saída dele vira o tipo do próximo pipe.
    public Pipeline<TSaida> Pipe<TSaida>(IFiltro<T, TSaida> filtro) =>
        new(filtro.Processar(_fluxo));

    // Termina o fluxo. Só aqui os dados começam a andar de fato.
    public void Para(IConsumidor<T> consumidor) => consumidor.Consumir(_fluxo);
}

public static class Pipeline
{
    public static Pipeline<T> De<T>(IProdutor<T> produtor) => new(produtor.Produzir());
}
