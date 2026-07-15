using System.Reflection;
using System.Text;

namespace task09;

/// <summary>
/// Загружает сборку по указанному пути и собирает описание её метаданных:
/// список классов, а по каждому классу — его атрибуты, конструкторы и методы
/// вместе с параметрами (имя и тип каждого параметра).
/// </summary>
public static class MetadataInspector
{
    /// <summary>Загружает сборку из файла и описывает её метаданные.</summary>
    public static string Describe(string assemblyPath)
    {
        Assembly assembly = Assembly.LoadFrom(assemblyPath);
        return Describe(assembly);
    }

    /// <summary>Описывает метаданные уже загруженной сборки.</summary>
    public static string Describe(Assembly assembly)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Сборка: {assembly.GetName().Name}");

        foreach (var type in assembly.GetExportedTypes().Where(type => type.IsClass))
        {
            builder.AppendLine($"Класс: {type.FullName}");

            foreach (var attribute in type.GetCustomAttributes())
            {
                // Пропускаем служебные атрибуты компилятора (например, разметку
                // ссылочной допустимости null), оставляя только содержательные.
                if (attribute.GetType().Namespace == "System.Runtime.CompilerServices")
                {
                    continue;
                }

                builder.AppendLine($"  Атрибут: {attribute.GetType().Name}");
            }

            foreach (var constructor in type.GetConstructors())
            {
                builder.AppendLine($"  Конструктор: {type.Name}({FormatParameters(constructor.GetParameters())})");
            }

            var methods = type.GetMethods(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
            foreach (var method in methods)
            {
                builder.AppendLine(
                    $"  Метод: {method.ReturnType.Name} {method.Name}({FormatParameters(method.GetParameters())})");
            }
        }

        return builder.ToString();
    }

    private static string FormatParameters(ParameterInfo[] parameters)
    {
        return string.Join(", ", parameters.Select(parameter => $"{parameter.ParameterType.Name} {parameter.Name}"));
    }
}
