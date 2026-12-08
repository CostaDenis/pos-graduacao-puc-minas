using PipesAndFilters;
using PipesAndFilters.Filtros;

var caminho = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "logs.txt");
var rejeitadas = new List<string>();

// Montagem do pipeline: cada .Pipe() encaixa um filtro, como peças de lego.
// Para acrescentar, remover ou reordenar uma etapa, basta mexer numa linha.
Pipeline.De(new LeitorDeArquivo(caminho))           // Producer:    arquivo -> string
    .Pipe(new ParserDeLog(rejeitadas.Add))          // Transformer: string  -> RegistroLog
    .Pipe(new MascaradorDeEmail())                  // Transformer: RegistroLog -> RegistroLog
    .Pipe(new FiltroPorNivel("ERROR", "WARN"))      // Tester:      descarta INFO/DEBUG
    .Para(new ImpressoraNoConsole());               // Consumer:    imprime

if (rejeitadas.Count > 0)
{
    Console.WriteLine($"\n{rejeitadas.Count} linha(s) rejeitada(s) por formato inválido:");
    foreach (var linha in rejeitadas)
        Console.WriteLine($"  - {linha}");
}
