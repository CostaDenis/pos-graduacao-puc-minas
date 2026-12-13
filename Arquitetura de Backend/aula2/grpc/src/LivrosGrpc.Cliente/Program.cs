using Grpc.Core;
using Grpc.Net.Client;
using LivrosGrpc.Contrato;

// Garante os acentos em qualquer terminal.
Console.OutputEncoding = System.Text.Encoding.UTF8;

using var canal = GrpcChannel.ForAddress("http://localhost:5211");

// LivrosClient foi GERADO a partir do livros.proto.
// Chamar o servidor parece chamar um método local: não montamos URL nem JSON.
var cliente = new Livros.LivrosClient(canal);

Console.WriteLine("1. Obter um livro (unária)");
var livro = await cliente.ObterLivroAsync(new ObterLivroRequest { Id = "1" });
Mostrar(livro);

Console.WriteLine("\n2. Criar um livro (unária)");
var criado = await cliente.CriarLivroAsync(new CriarLivroRequest
{
    Titulo = "Building Microservices",
    Autor = "Sam Newman",
    Ano = 2015
});
Mostrar(criado);

Console.WriteLine("\n3. Listar os livros (server streaming: chegam um a um)");
using var chamada = cliente.ListarLivros(new ListarLivrosRequest());
await foreach (var item in chamada.ResponseStream.ReadAllAsync())
    Mostrar(item);

Console.WriteLine("\n4. Obter um livro que não existe");
try
{
    await cliente.ObterLivroAsync(new ObterLivroRequest { Id = "999" });
}
catch (RpcException e)
{
    Console.WriteLine($"   Erro {e.StatusCode}: {e.Status.Detail}");
}

Console.WriteLine("\n5. Criar um livro sem título");
try
{
    await cliente.CriarLivroAsync(new CriarLivroRequest { Autor = "Sam Newman", Ano = 2015 });
}
catch (RpcException e)
{
    Console.WriteLine($"   Erro {e.StatusCode}: {e.Status.Detail}");
}

static void Mostrar(Livro livro) =>
    Console.WriteLine($"   {livro.Titulo} - {livro.Autor} ({livro.Ano}) | id: {livro.Id}");
