using PluginContracts;
using task10;

namespace task10tests;

public class PluginLoaderTests
{
    // Каталог, куда сборка складывает dll плагинов (см. task10tests.csproj).
    private static string PluginsDirectory => Path.Combine(AppContext.BaseDirectory, "plugins");

    [Fact]
    public void OrderByDependencies_PlacesDependencyBeforeDependent()
    {
        var descriptors = new[]
        {
            new PluginDescriptor("Beta", new[] { "Alpha" }),
            new PluginDescriptor("Alpha", Array.Empty<string>()),
        };

        var order = PluginLoader.OrderByDependencies(descriptors).ToList();

        Assert.True(order.IndexOf("Alpha") < order.IndexOf("Beta"));
    }

    [Fact]
    public void OrderByDependencies_ResolvesChainOfDependencies()
    {
        var descriptors = new[]
        {
            new PluginDescriptor("C", new[] { "B" }),
            new PluginDescriptor("B", new[] { "A" }),
            new PluginDescriptor("A", Array.Empty<string>()),
        };

        var order = PluginLoader.OrderByDependencies(descriptors);

        Assert.Equal(new[] { "A", "B", "C" }, order);
    }

    [Fact]
    public void OrderByDependencies_ThrowsOnCyclicDependency()
    {
        var descriptors = new[]
        {
            new PluginDescriptor("A", new[] { "B" }),
            new PluginDescriptor("B", new[] { "A" }),
        };

        Assert.Throws<InvalidOperationException>(() => PluginLoader.OrderByDependencies(descriptors));
    }

    [Fact]
    public void OrderByDependencies_ThrowsWhenDependencyMissing()
    {
        var descriptors = new[]
        {
            new PluginDescriptor("A", new[] { "DoesNotExist" }),
        };

        Assert.Throws<InvalidOperationException>(() => PluginLoader.OrderByDependencies(descriptors));
    }

    [Fact]
    public void LoadPlugins_DiscoversPluginsFromDirectoryInDependencyOrder()
    {
        var loader = new PluginLoader();

        var plugins = loader.LoadPlugins(PluginsDirectory);

        var names = plugins.Select(plugin => plugin.GetType().Name).ToList();
        Assert.Contains("AlphaPlugin", names);
        Assert.Contains("BetaPlugin", names);
        Assert.True(names.IndexOf("AlphaPlugin") < names.IndexOf("BetaPlugin"));
    }

    [Fact]
    public void Run_ExecutesEveryDiscoveredPlugin()
    {
        using var output = new StringWriter();
        var originalOut = Console.Out;
        Console.SetOut(output);
        try
        {
            var loader = new PluginLoader();
            loader.Run(PluginsDirectory);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        string text = output.ToString();
        Assert.Contains("AlphaPlugin выполнен", text);
        Assert.Contains("BetaPlugin выполнен", text);
        // Зависимость выполняется раньше зависимого плагина.
        Assert.True(text.IndexOf("AlphaPlugin", StringComparison.Ordinal)
                    < text.IndexOf("BetaPlugin", StringComparison.Ordinal));
    }
}
