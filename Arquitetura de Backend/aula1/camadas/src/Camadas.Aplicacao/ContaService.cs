using Camadas.Dominio;

namespace Camadas.Aplicacao;

// Camada de APLICAÇÃO: coordena os casos de uso.
// Ela não tem regra de negócio própria: busca a entidade, pede para o domínio
// executar a regra e manda o repositório salvar.
public class ContaService(IContaRepositorio repositorio)
{
    public ContaDto AbrirConta(string titular)
    {
        var conta = new Conta(titular);
        repositorio.Salvar(conta);
        return ContaDto.De(conta);
    }

    public ContaDto? Obter(Guid id)
    {
        var conta = repositorio.ObterPorId(id);
        return conta is null ? null : ContaDto.De(conta);
    }

    public IEnumerable<ContaDto> Listar() =>
        repositorio.Listar().Select(ContaDto.De);

    public ContaDto? Depositar(Guid id, decimal valor)
    {
        var conta = repositorio.ObterPorId(id);
        if (conta is null) return null;

        conta.Depositar(valor);
        repositorio.Salvar(conta);
        return ContaDto.De(conta);
    }

    public ContaDto? Sacar(Guid id, decimal valor)
    {
        var conta = repositorio.ObterPorId(id);
        if (conta is null) return null;

        conta.Sacar(valor);
        repositorio.Salvar(conta);
        return ContaDto.De(conta);
    }
}
