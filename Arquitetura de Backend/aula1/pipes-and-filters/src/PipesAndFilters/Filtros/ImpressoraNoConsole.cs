namespace PipesAndFilters.Filtros;

// CONSUMER: fim do fluxo. Aqui imprime no console, mas poderia gravar
// no banco, enviar e-mail ou publicar numa fila (bastaria outro IConsumidor).
public class ImpressoraNoConsole : IConsumidor<RegistroLog>
{
    public void Consumir(IEnumerable<RegistroLog> entrada)
    {
        var total = 0;

        foreach (var registro in entrada)
        {
            Console.WriteLine($"[{registro.Data:HH:mm:ss}] {registro.Nivel,-5} {registro.Mensagem}");
            total++;
        }

        Console.WriteLine($"\n{total} registro(s) relevante(s).");
    }
}
