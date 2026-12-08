namespace Camadas.Dominio;

// Camada de DOMÍNIO: guarda as regras de negócio e as invariantes.
// Invariante desta entidade: o saldo nunca pode ficar negativo.
public class Conta
{
    public Guid Id { get; }
    public string Titular { get; }
    public decimal Saldo { get; private set; }

    public Conta(string titular)
    {
        if (string.IsNullOrWhiteSpace(titular))
            throw new RegraDeNegocioException("O titular é obrigatório.");

        Id = Guid.NewGuid();
        Titular = titular;
        Saldo = 0;
    }

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
            throw new RegraDeNegocioException("O valor do depósito deve ser positivo.");

        Saldo += valor;
    }

    public void Sacar(decimal valor)
    {
        if (valor <= 0)
            throw new RegraDeNegocioException("O valor do saque deve ser positivo.");

        if (valor > Saldo)
            throw new RegraDeNegocioException("Saldo insuficiente.");

        Saldo -= valor;
    }
}
