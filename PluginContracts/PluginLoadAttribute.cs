namespace PluginContracts;

/// <summary>
/// Помечает класс как плагин, который загрузчик должен создать и выполнить.
/// В конструкторе перечисляются имена плагинов, от которых зависит данный —
/// они должны быть загружены раньше.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class PluginLoadAttribute : Attribute
{
    public string[] Dependencies { get; }

    public PluginLoadAttribute(params string[] dependencies)
    {
        Dependencies = dependencies;
    }
}
