using System.Collections.Concurrent;
using Camadas.Dominio;

namespace Camadas.Infraestrutura;

// Camada de INFRAESTRUTURA: implementa o contrato definido no domínio.
// Aqui é em memória, mas poderia ser um ContaRepositorioPostgres
// sem nenhuma mudança nas outras camadas.
public class ContaRepositorioEmMemoria : IContaRepositorio
{
    private readonly ConcurrentDictionary<Guid, Conta> _contas = new();

    public Conta? ObterPorId(Guid id) => _contas.GetValueOrDefault(id);

    public IEnumerable<Conta> Listar() => _contas.Values;

    public void Salvar(Conta conta) => _contas[conta.Id] = conta;
}
