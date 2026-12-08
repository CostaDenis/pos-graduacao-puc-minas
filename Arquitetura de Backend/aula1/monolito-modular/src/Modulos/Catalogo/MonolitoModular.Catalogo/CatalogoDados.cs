using System.Collections.Concurrent;

namespace MonolitoModular.Catalogo;

// Os dados do Catálogo pertencem SÓ ao Catálogo.
// Com um banco de verdade, seria algo como um schema "catalogo" próprio,
// que nenhum outro módulo consulta direto.
internal class CatalogoDados
{
    public ConcurrentDictionary<Guid, Produto> Produtos { get; } = new();

    public CatalogoDados()
    {
        // Produtos de exemplo com ids fixos, para facilitar os testes.
        Adicionar(new Produto(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Teclado", 150m));
        Adicionar(new Produto(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Mouse", 80m));
    }

    public void Adicionar(Produto produto) => Produtos[produto.Id] = produto;
}
