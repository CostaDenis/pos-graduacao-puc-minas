using System.Text.RegularExpressions;

namespace PipesAndFilters.Filtros;

// TRANSFORMER: esconde e-mails das mensagens (LGPD).
// Recebe e devolve RegistroLog, então pode ser encaixado ou removido
// do pipeline sem afetar os outros filtros.
public partial class MascaradorDeEmail : IFiltro<RegistroLog, RegistroLog>
{
    public IEnumerable<RegistroLog> Processar(IEnumerable<RegistroLog> entrada)
    {
        foreach (var registro in entrada)
            yield return registro with { Mensagem = Email().Replace(registro.Mensagem, "$1***@$2") };
    }

    // joao.silva@email.com -> j***@email.com
    [GeneratedRegex(@"\b(\w)[\w.]*@([\w.]+)")]
    private static partial Regex Email();
}
