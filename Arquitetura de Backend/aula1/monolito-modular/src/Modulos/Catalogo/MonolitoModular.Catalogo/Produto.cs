namespace MonolitoModular.Catalogo;

// "internal": só existe dentro deste módulo.
// Outro módulo não consegue nem referenciar esta classe.
internal class Produto(Guid id, string nome, decimal preco)
{
    public Guid Id { get; } = id;
    public string Nome { get; } = nome;
    public decimal Preco { get; } = preco;
}
