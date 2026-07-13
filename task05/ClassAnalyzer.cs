using System.Reflection;

namespace task05;

/// <summary>
/// Анализирует структуру переданного типа с помощью рефлексии:
/// методы, параметры, поля, свойства и атрибуты.
/// </summary>
public class ClassAnalyzer
{
    private readonly Type _type;

    public ClassAnalyzer(Type type) => _type = type;

    // Имена публичных методов экземпляра.
    public IEnumerable<string> GetPublicMethods()
        => _type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Select(m => m.Name);

    // Имена параметров публичного метода с указанным именем.
    public IEnumerable<string> GetMethodParams(string methodName)
        => _type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.Name == methodName)
                .SelectMany(m => m.GetParameters())
                .Select(p => p.Name!);

    // Имена всех полей экземпляра, включая приватные.
    public IEnumerable<string> GetAllFields()
        => _type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Select(f => f.Name);

    // Имена всех свойств экземпляра.
    public IEnumerable<string> GetProperties()
        => _type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Select(p => p.Name);

    // Наличие у типа атрибута указанного вида.
    public bool HasAttribute<T>() where T : Attribute
        => _type.IsDefined(typeof(T), false);
}
