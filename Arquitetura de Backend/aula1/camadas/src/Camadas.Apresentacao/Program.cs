using Camadas.Aplicacao;
using Camadas.Dominio;
using Camadas.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

// Aqui as camadas são "montadas": a apresentação liga o contrato do domínio
// à implementação da infraestrutura. Para trocar o banco, só muda esta linha.
builder.Services.AddSingleton<IContaRepositorio, ContaRepositorioEmMemoria>();
builder.Services.AddScoped<ContaService>();

var app = builder.Build();

// Camada de APRESENTAÇÃO: traduz HTTP <-> casos de uso.
// Não tem regra de negócio, só recebe a requisição, chama a aplicação
// e converte o resultado em uma resposta HTTP.

app.MapGet("/contas", (ContaService service) => service.Listar());

app.MapGet("/contas/{id:guid}", (Guid id, ContaService service) =>
    Responder(() => service.Obter(id)));

app.MapPost("/contas", (AbrirContaRequest request, ContaService service) =>
{
    try
    {
        var conta = service.AbrirConta(request.Titular);
        return Results.Created($"/contas/{conta.Id}", conta);
    }
    catch (RegraDeNegocioException e)
    {
        return Results.BadRequest(new { erro = e.Message });
    }
});

app.MapPost("/contas/{id:guid}/depositos", (Guid id, MovimentoRequest request, ContaService service) =>
    Responder(() => service.Depositar(id, request.Valor)));

app.MapPost("/contas/{id:guid}/saques", (Guid id, MovimentoRequest request, ContaService service) =>
    Responder(() => service.Sacar(id, request.Valor)));

app.Run();

static IResult Responder(Func<ContaDto?> acao)
{
    try
    {
        var conta = acao();
        return conta is null ? Results.NotFound() : Results.Ok(conta);
    }
    catch (RegraDeNegocioException e)
    {
        return Results.BadRequest(new { erro = e.Message });
    }
}

record AbrirContaRequest(string Titular);
record MovimentoRequest(decimal Valor);
