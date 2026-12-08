using Camadas.Dominio;

namespace Camadas.Aplicacao;

// DTO: o que sai da aplicação para a apresentação.
// A entidade de domínio não "vaza" para fora.
public record ContaDto(Guid Id, string Titular, decimal Saldo)
{
    public static ContaDto De(Conta conta) => new(conta.Id, conta.Titular, conta.Saldo);
}
