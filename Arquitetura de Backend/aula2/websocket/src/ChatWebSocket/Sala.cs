using System.Threading.Channels;

namespace ChatWebSocket;

public record Mensagem(long Numero, string Autor, string Texto);

// Guarda quem está conectado e distribui as mensagens. Tudo em memória.
public class Sala
{
    private const int TamanhoDoHistorico = 50;
    private const int TamanhoDaFila = 100;

    private readonly Lock _trava = new();
    private readonly HashSet<Channel<Mensagem>> _filas = [];
    private readonly Queue<Mensagem> _historico = new();
    private long _ultimoNumero;

    public Channel<Mensagem> Entrar(long desde)
    {
        // PRESSÃO DE CONSUMO: cada cliente tem a própria fila, com limite. Se ele for lento e a fila
        // encher, perde as mensagens mais antigas, mas não trava os outros nem esgota a memória.
        var fila = Channel.CreateBounded<Mensagem>(
            new BoundedChannelOptions(TamanhoDaFila) { FullMode = BoundedChannelFullMode.DropOldest });

        lock (_trava)
        {
            // O servidor reiniciou e a numeração recomeçou: manda o histórico todo.
            if (desde > _ultimoNumero) desde = 0;

            // RECONEXÃO: entrega primeiro o que o cliente perdeu enquanto estava fora.
            foreach (var mensagem in _historico.Where(m => m.Numero > desde))
                fila.Writer.TryWrite(mensagem);

            _filas.Add(fila);
        }

        return fila;
    }

    public void Sair(Channel<Mensagem> fila)
    {
        lock (_trava) _filas.Remove(fila);
        fila.Writer.TryComplete();
    }

    public void Publicar(string autor, string texto)
    {
        // ORDENAÇÃO: numerar e colocar nas filas dentro da mesma trava garante
        // que todos recebam as mensagens na mesma ordem.
        lock (_trava)
        {
            var mensagem = new Mensagem(++_ultimoNumero, autor, texto);

            _historico.Enqueue(mensagem);
            if (_historico.Count > TamanhoDoHistorico) _historico.Dequeue();

            foreach (var fila in _filas)
                fila.Writer.TryWrite(mensagem);
        }
    }
}
