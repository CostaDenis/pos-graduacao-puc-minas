using MonolitoModular.Catalogo;
using MonolitoModular.Pedidos;

// HOST: o único executável. Todos os módulos rodam no mesmo processo
// e são implantados juntos (uma implantação só = monólito).
// O Host só "pluga" os módulos e não tem regra de negócio.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCatalogo();
builder.Services.AddPedidos();

var app = builder.Build();

app.MapCatalogo();
app.MapPedidos();

app.Run();
