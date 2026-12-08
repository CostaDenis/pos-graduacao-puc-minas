namespace Camadas.Dominio;

// O domínio define O QUE precisa (o contrato), e a infraestrutura define COMO.
// Assim dá para trocar a implementação (memória, Postgres, SQL Server...)
// sem mexer nas camadas de cima (princípio aberto-fechado).
public interface IContaRepositorio
{
    Conta? ObterPorId(Guid id);
    IEnumerable<Conta> Listar();
    void Salvar(Conta conta);
}
