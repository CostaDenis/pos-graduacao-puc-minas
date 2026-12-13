using LivrosGrpc.Servidor;

var builder = WebApplication.CreateBuilder(args);

// O gRPC roda sobre HTTP/2, que está configurado no appsettings.json (Kestrel -> Protocols).
builder.Services.AddGrpc();

// Singleton para manter a lista em memória: por padrão, o gRPC cria um LivrosService por chamada.
builder.Services.AddSingleton<LivrosService>();

var app = builder.Build();

app.MapGrpcService<LivrosService>();

app.Run();
