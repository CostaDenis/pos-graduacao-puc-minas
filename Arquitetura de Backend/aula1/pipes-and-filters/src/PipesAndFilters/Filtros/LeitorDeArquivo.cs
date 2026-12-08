namespace PipesAndFilters.Filtros;

// PRODUCER: lê o arquivo linha por linha.
public class LeitorDeArquivo(string caminho) : IProdutor<string>
{
    public IEnumerable<string> Produzir()
    {
        foreach (var linha in File.ReadLines(caminho))
            yield return linha;
    }
}
