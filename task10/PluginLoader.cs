using System.Reflection;
using PluginContracts;

namespace task10;

/// <summary>Описание плагина: его имя и имена плагинов, от которых он зависит.</summary>
public sealed record PluginDescriptor(string Name, IReadOnlyList<string> Dependencies);

/// <summary>
/// Обнаруживает плагины в каталоге, упорядочивает их с учётом зависимостей
/// и создаёт экземпляры в порядке «сначала зависимости, потом зависимые».
/// </summary>
public sealed class PluginLoader
{
    /// <summary>
    /// Находит все плагины в каталоге и возвращает их экземпляры в том порядке,
    /// в котором их следует выполнять.
    /// </summary>
    public IReadOnlyList<IPlugin> LoadPlugins(string directory)
    {
        var discovered = Discover(directory);

        var descriptors = discovered.Values
            .Select(info => new PluginDescriptor(info.Name, info.Dependencies))
            .ToList();

        var instances = new List<IPlugin>();
        foreach (var name in OrderByDependencies(descriptors))
        {
            instances.Add((IPlugin)Activator.CreateInstance(discovered[name].Type)!);
        }

        return instances;
    }

    /// <summary>Загружает плагины и выполняет их <see cref="IPlugin.Execute"/> в правильном порядке.</summary>
    public IReadOnlyList<IPlugin> Run(string directory)
    {
        var plugins = LoadPlugins(directory);

        foreach (var plugin in plugins)
        {
            plugin.Execute();
        }

        return plugins;
    }

    /// <summary>
    /// Топологически упорядочивает плагины: каждая зависимость встаёт раньше
    /// зависящего от неё плагина. Бросает исключение при циклах и при ссылке
    /// на отсутствующий плагин.
    /// </summary>
    public static IReadOnlyList<string> OrderByDependencies(IReadOnlyCollection<PluginDescriptor> plugins)
    {
        var byName = plugins.ToDictionary(plugin => plugin.Name);
        var ordered = new List<string>();
        var state = new Dictionary<string, VisitState>();

        void Visit(string name)
        {
            if (state.TryGetValue(name, out var current))
            {
                if (current == VisitState.InProgress)
                {
                    throw new InvalidOperationException(
                        $"Обнаружена циклическая зависимость плагинов с участием «{name}».");
                }

                if (current == VisitState.Done)
                {
                    return;
                }
            }

            if (!byName.TryGetValue(name, out var descriptor))
            {
                throw new InvalidOperationException(
                    $"Плагин «{name}» указан как зависимость, но не найден среди загруженных.");
            }

            state[name] = VisitState.InProgress;
            foreach (var dependency in descriptor.Dependencies)
            {
                Visit(dependency);
            }
            state[name] = VisitState.Done;
            ordered.Add(name);
        }

        foreach (var plugin in plugins)
        {
            Visit(plugin.Name);
        }

        return ordered;
    }

    private static Dictionary<string, PluginTypeInfo> Discover(string directory)
    {
        var discovered = new Dictionary<string, PluginTypeInfo>();

        foreach (var file in Directory.GetFiles(directory, "*.dll"))
        {
            Assembly assembly;
            try
            {
                assembly = Assembly.LoadFrom(file);
            }
            catch (BadImageFormatException)
            {
                continue; // не управляемая .NET-сборка — пропускаем
            }

            foreach (var type in SafeGetTypes(assembly))
            {
                var attribute = type.GetCustomAttribute<PluginLoadAttribute>();
                if (attribute is not null && typeof(IPlugin).IsAssignableFrom(type))
                {
                    discovered[type.Name] = new PluginTypeInfo(type.Name, type, attribute.Dependencies);
                }
            }
        }

        return discovered;
    }

    private static IEnumerable<Type> SafeGetTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(type => type is not null).Cast<Type>();
        }
    }

    private enum VisitState
    {
        InProgress,
        Done
    }

    private sealed record PluginTypeInfo(string Name, Type Type, IReadOnlyList<string> Dependencies);
}
