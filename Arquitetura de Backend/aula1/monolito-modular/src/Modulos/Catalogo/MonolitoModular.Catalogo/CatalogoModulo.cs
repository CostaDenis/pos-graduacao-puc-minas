using MonolitoModular.Catalogo.Contratos;

namespace MonolitoModular.Catalogo;

// Implementação do contrato público. Traduz a entidade interna (Produto)
// para o formato público (ProdutoInfo).
internal class CatalogoModulo(CatalogoDados dados) : ICatalogoModulo
{
    public ProdutoInfo? ObterProduto(Guid produtoId) =>
        dados.Produtos.TryGetValue(produtoId, out var produto)
            ? new ProdutoInfo(produto.Id, produto.Nome, produto.Preco)
            : null;
}
