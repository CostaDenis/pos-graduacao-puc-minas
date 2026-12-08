using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MonolitoModular.Catalogo.Contratos;

namespace MonolitoModular.Catalogo;

// A única classe PÚBLICA do módulo: é por ela que o Host "pluga" o módulo.
public static class CatalogoExtensions
{
    public static IServiceCollection AddCatalogo(this IServiceCollection services)
    {
        services.AddSingleton<CatalogoDados>();
        services.AddScoped<ICatalogoModulo, CatalogoModulo>();
        return services;
    }

    public static IEndpointRouteBuilder MapCatalogo(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/catalogo/produtos");

        grupo.MapGet("/", (CatalogoDados dados) =>
            dados.Produtos.Values.Select(p => new ProdutoInfo(p.Id, p.Nome, p.Preco)));

        grupo.MapPost("/", (NovoProdutoRequest request, CatalogoDados dados) =>
        {
            if (string.IsNullOrWhiteSpace(request.Nome) || request.Preco <= 0)
                return Results.BadRequest(new { erro = "Nome obrigatório e preço positivo." });

            var produto = new Produto(Guid.NewGuid(), request.Nome, request.Preco);
            dados.Adicionar(produto);
            return Results.Created($"/catalogo/produtos/{produto.Id}",
                new ProdutoInfo(produto.Id, produto.Nome, produto.Preco));
        });

        return app;
    }
}

internal record NovoProdutoRequest(string Nome, decimal Preco);
