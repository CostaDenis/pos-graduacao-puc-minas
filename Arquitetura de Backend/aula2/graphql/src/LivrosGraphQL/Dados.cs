using System.Collections.Concurrent;

namespace LivrosGraphQL;

public record Autor(int Id, string Nome, string Pais);

public record Livro(int Id, string Titulo, int Ano, int AutorId);

// "Banco de dados" em memória: os dados somem quando a API é reiniciada.
// Cada busca escreve no console, para dar para ver quantas "consultas ao banco" uma query faz.
public class Dados(ILogger<Dados> logger)
{
    private readonly ConcurrentDictionary<int, Autor> _autores = new()
    {
        [1] = new Autor(1, "Robert C. Martin", "Estados Unidos"),
        [2] = new Autor(2, "Eric Evans", "Estados Unidos")
    };

    private readonly ConcurrentDictionary<int, Livro> _livros = new()
    {
        [1] = new Livro(1, "Clean Code", 2008, AutorId: 1),
        [2] = new Livro(2, "Clean Architecture", 2017, AutorId: 1),
        [3] = new Livro(3, "Domain-Driven Design", 2003, AutorId: 2)
    };

    private int _ultimoId = 3;

    public IEnumerable<Livro> ListarLivros()
    {
        logger.LogInformation("BANCO: listando os livros");
        return _livros.Values;
    }

    public Livro? ObterLivro(int id)
    {
        logger.LogInformation("BANCO: buscando o livro {Id}", id);
        return _livros.GetValueOrDefault(id);
    }

    public IReadOnlyDictionary<int, Autor> ObterAutores(IReadOnlyList<int> ids)
    {
        logger.LogInformation("BANCO: buscando os autores [{Ids}]", string.Join(", ", ids));
        return ids.Where(_autores.ContainsKey).ToDictionary(id => id, id => _autores[id]);
    }

    public bool AutorExiste(int id) => _autores.ContainsKey(id);

    public Livro CriarLivro(string titulo, int ano, int autorId)
    {
        var livro = new Livro(Interlocked.Increment(ref _ultimoId), titulo, ano, autorId);
        _livros[livro.Id] = livro;
        return livro;
    }
}
