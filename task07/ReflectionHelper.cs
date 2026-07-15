using System.Reflection;
using System.Text;

namespace task07;

/// <summary>
/// Разбирает произвольный тип через рефлексию и вытаскивает метаданные,
/// заданные пользовательскими атрибутами <see cref="DisplayNameAttribute"/>
/// и <see cref="VersionAttribute"/>.
/// </summary>
public static class ReflectionHelper
{
    /// <summary>Печатает сведения о типе в стандартный вывод.</summary>
    public static void PrintTypeInfo(Type type) => PrintTypeInfo(type, Console.Out);

    /// <summary>
    /// Печатает сведения о типе в указанный поток. Перегрузка с явным
    /// <paramref name="writer"/> удобна для модульных тестов.
    /// </summary>
    public static void PrintTypeInfo(Type type, TextWriter writer)
    {
        writer.Write(Describe(type));
    }

    /// <summary>
    /// Собирает текстовое описание типа: отображаемое имя, версию,
    /// а также методы и свойства, у которых задан <see cref="DisplayNameAttribute"/>.
    /// </summary>
    public static string Describe(Type type)
    {
        var builder = new StringBuilder();

        var classDisplayName = type.GetCustomAttribute<DisplayNameAttribute>();
        builder.AppendLine(classDisplayName is null
            ? $"Класс {type.Name}: отображаемое имя не задано"
            : $"Класс: {classDisplayName.DisplayName}");

        var version = type.GetCustomAttribute<VersionAttribute>();
        if (version is not null)
        {
            builder.AppendLine($"Версия: {version.Major}.{version.Minor}");
        }

        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            var methodDisplayName = method.GetCustomAttribute<DisplayNameAttribute>();
            if (methodDisplayName is not null)
            {
                builder.AppendLine($"Метод {method.Name}: {methodDisplayName.DisplayName}");
            }
        }

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var propertyDisplayName = property.GetCustomAttribute<DisplayNameAttribute>();
            if (propertyDisplayName is not null)
            {
                builder.AppendLine($"Свойство {property.Name}: {propertyDisplayName.DisplayName}");
            }
        }

        return builder.ToString();
    }
}
