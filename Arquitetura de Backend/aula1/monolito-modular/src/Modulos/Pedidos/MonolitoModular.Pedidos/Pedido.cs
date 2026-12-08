namespace MonolitoModular.Pedidos;

// O pedido guarda uma CÓPIA do nome e do preço no momento da compra.
// Ele não depende dos dados do Catálogo depois de criado: se o preço
// mudar no Catálogo, o pedido continua com o valor que foi cobrado.
internal class Pedido
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid ProdutoId { get; init; }
    public string NomeProduto { get; init; } = "";
    public decimal PrecoUnitario { get; init; }
    public int Quantidade { get; init; }
    public decimal Total => PrecoUnitario * Quantidade;
}
