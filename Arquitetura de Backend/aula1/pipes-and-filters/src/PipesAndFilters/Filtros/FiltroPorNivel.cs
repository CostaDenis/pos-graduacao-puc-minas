namespace PipesAndFilters.Filtros;

// TESTER: deixa passar só os registros com os níveis informados.
// Os registros que não passam no critério são descartados.
public class FiltroPorNivel(params string[] niveis) : IFiltro<RegistroLog, RegistroLog>
{
    private readonly HashSet<string> _niveis = [.. niveis];

    public IEnumerable<RegistroLog> Processar(IEnumerable<RegistroLog> entrada)
    {
        foreach (var registro in entrada)
        {
            if (_niveis.Contains(registro.Nivel))
                yield return registro;
        }
    }
}
