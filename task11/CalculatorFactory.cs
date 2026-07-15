using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace task11;

/// <summary>
/// Создаёт класс Calculator во время выполнения программы: компилирует его
/// исходный текст с помощью Roslyn и возвращает готовый экземпляр.
///
/// Исходное определение из задания дополнено фразой «: ICalculator» — это и есть
/// та самая модификация, которая позволяет привести полученный объект к
/// известному интерфейсу и вызывать методы напрямую, минуя рефлексию.
/// </summary>
public static class CalculatorFactory
{
    private const string CalculatorSource = @"
using task11;

namespace Generated
{
    public class Calculator : ICalculator
    {
        public int Add(int a, int b) => a + b;
        public int Minus(int a, int b) => a - b;
        public int Mul(int a, int b) => a * b;
        public int Div(int a, int b) => a / b;
    }
}";

    /// <summary>Компилирует и создаёт экземпляр Calculator, приведённый к <see cref="ICalculator"/>.</summary>
    public static ICalculator CreateCalculator()
    {
        Assembly assembly = Compile(CalculatorSource, "GeneratedCalculator");

        Type calculatorType = assembly.GetType("Generated.Calculator")
            ?? throw new InvalidOperationException("Сгенерированный тип Generated.Calculator не найден.");

        object instance = Activator.CreateInstance(calculatorType)
            ?? throw new InvalidOperationException("Не удалось создать экземпляр Calculator.");

        // Приведение к интерфейсу — дальше методы вызываются напрямую, без рефлексии.
        return (ICalculator)instance;
    }

    private static Assembly Compile(string source, string assemblyName)
    {
        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(source);

        // В качестве ссылок берём все уже загруженные сборки (там есть базовые
        // типы .NET) и дополнительно — сборку с интерфейсом ICalculator.
        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => !assembly.IsDynamic && !string.IsNullOrEmpty(assembly.Location))
            .Select(assembly => (MetadataReference)MetadataReference.CreateFromFile(assembly.Location))
            .ToList();
        references.Add(MetadataReference.CreateFromFile(typeof(ICalculator).Assembly.Location));

        var compilation = CSharpCompilation.Create(
            assemblyName,
            new[] { syntaxTree },
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        using var stream = new MemoryStream();
        var emitResult = compilation.Emit(stream);

        if (!emitResult.Success)
        {
            var errors = emitResult.Diagnostics
                .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                .Select(diagnostic => diagnostic.GetMessage());
            throw new InvalidOperationException(
                "Не удалось скомпилировать сгенерированный класс: " + string.Join("; ", errors));
        }

        stream.Seek(0, SeekOrigin.Begin);
        return Assembly.Load(stream.ToArray());
    }
}
