using ChatWebSocket;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<Sala>();

var app = builder.Build();

// Serve a página de chat (wwwroot/index.html).
app.UseFileServer();

var opcoes = new WebSocketOptions
{
    // Ping periódico: sem resposta no prazo, a conexão é considerada morta e é encerrada.
    KeepAliveInterval = TimeSpan.FromSeconds(15),
    KeepAliveTimeout = TimeSpan.FromSeconds(10)
};
// O CORS não protege WebSocket. Sem isto, uma página de outro site poderia abrir conexões aqui.
opcoes.AllowedOrigins.Add("http://localhost:5213");
app.UseWebSockets(opcoes);

// A conexão começa como um GET comum, que pede para trocar de protocolo (101 Switching Protocols).
// "desde" é o número da última mensagem que o cliente já recebeu (usado ao reconectar).
app.MapGet("/chat", async (HttpContext http, Sala sala, IHostApplicationLifetime vida, string autor, long desde = 0) =>
{
    if (!http.WebSockets.IsWebSocketRequest)
    {
        http.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    using var socket = await http.WebSockets.AcceptWebSocketAsync();

    // Daqui em diante não há mais requisição e resposta: a conexão fica aberta até um dos lados sair.
    await Conexao.AtenderAsync(socket, sala, autor, desde, vida.ApplicationStopping);
});

app.Run();
