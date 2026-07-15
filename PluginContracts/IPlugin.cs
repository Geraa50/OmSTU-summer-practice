namespace PluginContracts;

/// <summary>
/// Контракт плагина. Общая библиотека с интерфейсом и атрибутом вынесена
/// отдельно, чтобы и плагины, и загрузчик ссылались на одни и те же типы.
/// </summary>
public interface IPlugin
{
    void Execute();
}
