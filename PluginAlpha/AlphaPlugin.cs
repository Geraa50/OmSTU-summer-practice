using PluginContracts;

namespace PluginAlpha;

/// <summary>Самостоятельный плагин без зависимостей.</summary>
[PluginLoad]
public sealed class AlphaPlugin : IPlugin
{
    public void Execute()
    {
        Console.WriteLine("AlphaPlugin выполнен");
    }
}
