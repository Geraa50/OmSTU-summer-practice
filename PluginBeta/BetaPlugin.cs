using PluginContracts;

namespace PluginBeta;

/// <summary>
/// Плагин, зависящий от AlphaPlugin: загрузчик обязан создать AlphaPlugin
/// раньше, чем этот плагин.
/// </summary>
[PluginLoad("AlphaPlugin")]
public sealed class BetaPlugin : IPlugin
{
    public void Execute()
    {
        Console.WriteLine("BetaPlugin выполнен");
    }
}
