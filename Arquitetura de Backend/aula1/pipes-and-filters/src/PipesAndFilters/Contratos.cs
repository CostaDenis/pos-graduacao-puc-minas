namespace PipesAndFilters;

// Os CONTRATOS de cada tipo de filtro.
// Cada filtro só conhece o tipo que recebe e o tipo que devolve, e não sabe
// quem vem antes nem quem vem depois. Por isso dá para montar como lego.

// Producer: começo do fluxo, gera os dados iniciais.
public interface IProdutor<T>
{
    IEnumerable<T> Produzir();
}

// Transformer e Tester: recebem um fluxo e devolvem outro fluxo.
public interface IFiltro<TEntrada, TSaida>
{
    IEnumerable<TSaida> Processar(IEnumerable<TEntrada> entrada);
}

// Consumer: fim do fluxo, persiste ou envia os dados.
public interface IConsumidor<T>
{
    void Consumir(IEnumerable<T> entrada);
}

// O dado que trafega pelos pipes depois de ser interpretado.
public record RegistroLog(DateTime Data, string Nivel, string Mensagem);
