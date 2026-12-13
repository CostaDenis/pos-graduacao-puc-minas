namespace LivrosGraphQL;

// QUERY: as leituras. Cada método vira um campo do schema, e o método é o RESOLVER desse campo.
public class Query
{
    public IEnumerable<Livro> Livros(Dados dados) => dados.ListarLivros();

    // O "?" vira um campo que aceita null no schema: livro inexistente devolve null.
    public Livro? Livro(int id, Dados dados) => dados.ObterLivro(id);
}
