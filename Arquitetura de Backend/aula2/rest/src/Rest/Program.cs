using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text.Json;
using Rest;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// "Banco de dados" em memória: os dados somem quando a API é reiniciada.
var livros = new ConcurrentDictionary<Guid, Livro>();
var exemplo = new Livro(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Clean Code", "Robert C. Martin", 2008);
livros[exemplo.Id] = exemplo;

// A URI identifica o recurso (substantivo no plural) e o verbo HTTP diz a intenção.
// Por isso é "POST /livros", e não "POST /criarLivro".
var rotas = app.MapGroup("/livros");

// GET: solicitar recurso. Seguro: não altera nada no servidor.
rotas.MapGet("/", () => livros.Values);

rotas.MapGet("/{id:guid}", (Guid id, HttpContext http) =>
{
    if (!livros.TryGetValue(id, out var livro))
        return Results.NotFound();

    // ETag: identifica esta versão da representação.
    // Se o cliente já tem a mesma versão, responde 304 sem corpo e economiza rede.
    var etag = GerarETag(livro);
    http.Response.Headers.ETag = etag;

    return http.Request.Headers.IfNoneMatch == etag
        ? Results.StatusCode(StatusCodes.Status304NotModified)
        : Results.Ok(livro);
});

// POST: criar recurso. Não é idempotente: repetir a chamada cria outro livro.
rotas.MapPost("/", (LivroRequest request) =>
{
    var livro = new Livro(Guid.NewGuid(), request.Titulo ?? "", request.Autor ?? "", request.Ano);

    var erros = Validar(livro);
    if (erros.Count > 0) return Results.ValidationProblem(erros);

    livros[livro.Id] = livro;

    // 201 + cabeçalho Location apontando para o recurso criado.
    return Results.Created($"/livros/{livro.Id}", livro);
});

// PUT: atualizar o recurso ao todo. Idempotente: repetir a chamada dá o mesmo resultado.
rotas.MapPut("/{id:guid}", (Guid id, LivroRequest request) =>
{
    if (!livros.ContainsKey(id)) return Results.NotFound();

    var livro = new Livro(id, request.Titulo ?? "", request.Autor ?? "", request.Ano);

    var erros = Validar(livro);
    if (erros.Count > 0) return Results.ValidationProblem(erros);

    livros[id] = livro;
    return Results.Ok(livro);
});

// PATCH: atualizar o recurso parcialmente.
rotas.MapPatch("/{id:guid}", (Guid id, LivroPatchRequest request) =>
{
    if (!livros.TryGetValue(id, out var atual)) return Results.NotFound();

    var livro = atual with
    {
        Titulo = request.Titulo ?? atual.Titulo,
        Autor = request.Autor ?? atual.Autor,
        Ano = request.Ano ?? atual.Ano
    };

    var erros = Validar(livro);
    if (erros.Count > 0) return Results.ValidationProblem(erros);

    livros[id] = livro;
    return Results.Ok(livro);
});

// DELETE: excluir recurso. 204 = deu certo e não há corpo na resposta.
rotas.MapDelete("/{id:guid}", (Guid id) =>
    livros.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

app.Run();

static Dictionary<string, string[]> Validar(Livro livro)
{
    var erros = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(livro.Titulo)) erros["titulo"] = ["O título é obrigatório."];
    if (string.IsNullOrWhiteSpace(livro.Autor)) erros["autor"] = ["O autor é obrigatório."];
    if (livro.Ano <= 0) erros["ano"] = ["O ano deve ser maior que zero."];

    return erros;
}

// Hash do conteúdo: se o livro mudar, a ETag muda junto. As aspas fazem parte do formato.
static string GerarETag(Livro livro)
{
    var hash = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(livro));
    return $"\"{Convert.ToHexString(hash)[..16]}\"";
}
