using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace ChatWebSocket;

// Cuida de UM cliente conectado. Receber e enviar acontecem ao mesmo tempo e de forma independente:
// é isso que torna o canal bidirecional.
public static class Conexao
{
    private const int TamanhoMaximo = 4 * 1024;

    public static async Task AtenderAsync(
        WebSocket socket, Sala sala, string autor, long desde, CancellationToken ct)
    {
        var fila = sala.Entrar(desde);
        var envio = EnviarAsync(socket, fila.Reader, ct);

        try
        {
            while (await ReceberAsync(socket, ct) is { } texto)
            {
                if (!string.IsNullOrWhiteSpace(texto))
                    sala.Publicar(autor, texto);
            }

            // Termina os envios pendentes antes de fechar.
            sala.Sair(fila);
            await envio;

            // CloseStatus vazio: quem decidiu encerrar foi o servidor, porque a mensagem era grande demais.
            var motivo = socket.CloseStatus is null
                ? WebSocketCloseStatus.MessageTooBig
                : WebSocketCloseStatus.NormalClosure;
            await socket.CloseAsync(motivo, null, ct);
        }
        catch (Exception e) when (e is WebSocketException or OperationCanceledException)
        {
            // A conexão caiu sem se despedir (rede, aba fechada) ou o servidor está parando.
            // É uma situação normal em WebSocket: quem reconecta é o cliente.
        }
        finally
        {
            sala.Sair(fila);
        }
    }

    private static async Task EnviarAsync(WebSocket socket, ChannelReader<Mensagem> fila, CancellationToken ct)
    {
        try
        {
            await foreach (var mensagem in fila.ReadAllAsync(ct))
            {
                // O WebSocket só transporta texto ou bytes. O formato (aqui, JSON) quem define somos nós.
                var json = JsonSerializer.SerializeToUtf8Bytes(mensagem, JsonSerializerOptions.Web);
                await socket.SendAsync(json, WebSocketMessageType.Text, endOfMessage: true, ct);
            }
        }
        catch (Exception e) when (e is WebSocketException or OperationCanceledException)
        {
            // Mesma situação do AtenderAsync: a conexão caiu.
        }
    }

    // Devolve null quando a conversa deve terminar.
    private static async Task<string?> ReceberAsync(WebSocket socket, CancellationToken ct)
    {
        var buffer = new byte[TamanhoMaximo];
        var total = 0;

        // Uma mensagem pode chegar em vários pedaços: junta até o EndOfMessage.
        while (true)
        {
            if (total == buffer.Length) return null;

            var parte = await socket.ReceiveAsync(buffer.AsMemory(total), ct);
            if (parte.MessageType == WebSocketMessageType.Close) return null;

            total += parte.Count;
            if (parte.EndOfMessage) return Encoding.UTF8.GetString(buffer, 0, total);
        }
    }
}
