using System.Reflection;
using Microkernel.Contratos;

namespace Microkernel.Nucleo;

// Procura DLLs na pasta "plugins" e instancia toda classe que implementa
// IPluginDesconto. O núcleo não sabe quais plugins existem: ele descobre
// enquanto o programa roda.
public static class CarregadorDePlugins
{
    public static List<IPluginDesconto> Carregar(string pasta)
    {
        var plugins = new List<IPluginDesconto>();
        if (!Directory.Exists(pasta)) return plugins;

        foreach (var dll in Directory.GetFiles(pasta, "*.dll"))
        {
            var assembly = Assembly.LoadFrom(dll);

            var tipos = assembly.GetTypes()
                .Where(t => typeof(IPluginDesconto).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false });

            foreach (var tipo in tipos)
                plugins.Add((IPluginDesconto)Activator.CreateInstance(tipo)!);
        }

        return plugins;
    }
}
