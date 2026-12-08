namespace PipesAndFilters.Filtros;

// TRANSFORMER: converte texto (string) em RegistroLog e normaliza o nível
// ("error", "Error" e "ERROR" viram "ERROR").
// Contrato de REJEIÇÃO: uma linha fora do formato não derruba o fluxo.
// Ela é desviada para o canal de rejeitados e o resto segue normalmente.
public class ParserDeLog(Action<string> aoRejeitar) : IFiltro<string, RegistroLog>
{
    public IEnumerable<RegistroLog> Processar(IEnumerable<string> entrada)
    {
        foreach (var linha in entrada)
        {
            // Formato esperado: "2026-12-09 10:00:01 nivel mensagem"
            var partes = linha.Split(' ', 4);

            if (partes.Length < 4 || !DateTime.TryParse($"{partes[0]} {partes[1]}", out var data))
            {
                aoRejeitar(linha);
                continue;
            }

            yield return new RegistroLog(data, partes[2].ToUpperInvariant(), partes[3]);
        }
    }
}
