using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MonolitoModular.Catalogo.Contratos;

namespace MonolitoModular.Pedidos;

// Os dados do módulo Pedidos (só ele acessa).
internal class PedidosDados
{
    public ConcurrentDictionary<Guid, Pedido> Pedidos { get; } = new();
}

public static class PedidosExtensions
{
    public static IServiceCollection AddPedidos(this IServiceCollection services)
    {
        services.AddSingleton<PedidosDados>();
        return services;
    }

    public static IEndpointRouteBuilder MapPedidos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/pedidos");

        grupo.MapGet("/", (PedidosDados dados) => dados.Pedidos.Values);

        // Pedidos precisa do preço do produto, então pergunta ao Catálogo
        // pela interface pública (ICatalogoModulo). Ele não lê os dados do Catálogo.
        // Se ele lesse, se configuraria a "Intimidade Excessiva", um módulo lê o banco do outro
        grupo.MapPost("/", (NovoPedidoRequest request, ICatalogoModulo catalogo, PedidosDados dados) =>
        {
            if (request.Quantidade <= 0)
                return Results.BadRequest(new { erro = "A quantidade deve ser positiva." });

            var produto = catalogo.ObterProduto(request.ProdutoId);
            if (produto is null)
                return Results.BadRequest(new { erro = "Produto não encontrado no catálogo." });

            var pedido = new Pedido
            {
                ProdutoId = produto.Id,
                NomeProduto = produto.Nome,
                PrecoUnitario = produto.Preco,
                Quantidade = request.Quantidade
            };
            dados.Pedidos[pedido.Id] = pedido;

            return Results.Created($"/pedidos/{pedido.Id}", pedido);
        });

        return app;
    }
}

internal record NovoPedidoRequest(Guid ProdutoId, int Quantidade);
