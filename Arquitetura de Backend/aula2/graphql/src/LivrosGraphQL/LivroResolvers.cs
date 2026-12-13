namespace LivrosGraphQL;

// Acrescenta o campo "autor" ao tipo Livro e esconde o AutorId, que é um detalhe interno.
// Este resolver só executa se o cliente pedir o campo "autor".
[ExtendObjectType<Livro>(IgnoreProperties = [nameof(Livro.AutorId)])]
public class LivroResolvers
{
    public Task<Autor?> Autor([Parent] Livro livro, AutorPorIdDataLoader autores, CancellationToken ct) =>
        autores.LoadAsync(livro.AutorId, ct);
}

// O resolver de "autor" roda uma vez POR LIVRO. Se cada um fosse ao banco, listar N livros
// faria 1 + N consultas (o problema N+1). O DataLoader junta os ids e faz uma busca só.
public class AutorPorIdDataLoader(Dados dados, IBatchScheduler batchScheduler, DataLoaderOptions options)
    : BatchDataLoader<int, Autor>(batchScheduler, options)
{
    protected override Task<IReadOnlyDictionary<int, Autor>> LoadBatchAsync(
        IReadOnlyList<int> ids, CancellationToken ct) =>
        Task.FromResult(dados.ObterAutores(ids));
}
