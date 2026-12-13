using System.Collections.Concurrent;
using Grpc.Core;
using LivrosGrpc.Contrato;

namespace LivrosGrpc.Servidor;

// LivrosBase foi GERADA a partir do livros.proto. Aqui só implementamos as operações.
public class LivrosService : Livros.LivrosBase
{
    // "Banco de dados" em memória: os dados somem quando o servidor é reiniciado.
    private readonly ConcurrentDictionary<string, Livro> _livros = new();

    public LivrosService()
    {
        Salvar(new Livro { Id = "1", Titulo = "Clean Code", Autor = "Robert C. Martin", Ano = 2008 });
        Salvar(new Livro { Id = "2", Titulo = "Domain-Driven Design", Autor = "Eric Evans", Ano = 2003 });
    }

    public override Task<Livro> ObterLivro(ObterLivroRequest request, ServerCallContext context)
    {
        // O gRPC tem seus próprios códigos de status. NotFound faz o papel do 404.
        if (!_livros.TryGetValue(request.Id, out var livro))
            throw new RpcException(new Status(StatusCode.NotFound, $"Livro '{request.Id}' não encontrado."));

        return Task.FromResult(livro);
    }

    public override Task<Livro> CriarLivro(CriarLivroRequest request, ServerCallContext context)
    {
        // No proto3, campo não enviado chega com o valor padrão ("" ou 0), e não como null.
        // InvalidArgument faz o papel do 400.
        if (string.IsNullOrWhiteSpace(request.Titulo))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "O título é obrigatório."));

        var livro = new Livro
        {
            Id = Guid.NewGuid().ToString(),
            Titulo = request.Titulo,
            Autor = request.Autor,
            Ano = request.Ano
        };

        Salvar(livro);
        return Task.FromResult(livro);
    }

    public override async Task ListarLivros(
        ListarLivrosRequest request, IServerStreamWriter<Livro> responseStream, ServerCallContext context)
    {
        foreach (var livro in _livros.Values)
        {
            await responseStream.WriteAsync(livro, context.CancellationToken);

            // Pausa só para dar para ver no cliente os livros chegando um a um.
            await Task.Delay(500, context.CancellationToken);
        }
    }

    private void Salvar(Livro livro) => _livros[livro.Id] = livro;
}
