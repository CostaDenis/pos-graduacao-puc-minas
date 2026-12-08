namespace MonolitoModular.Catalogo.Contratos;

// CONTRATO PÚBLICO do módulo Catálogo.
// É a única porta de entrada que os outros módulos enxergam.
// Eles NÃO acessam as classes nem os dados internos do Catálogo.
public interface ICatalogoModulo
{
    ProdutoInfo? ObterProduto(Guid produtoId);
}

// O que o Catálogo aceita expor para fora (não é a entidade interna).
public record ProdutoInfo(Guid Id, string Nome, decimal Preco);
