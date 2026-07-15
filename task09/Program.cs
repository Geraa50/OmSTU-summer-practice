using task09;

// Приложение выводит метаданные библиотеки, путь к которой передаётся
// первым аргументом командной строки.

if (args.Length == 0)
{
    Console.Error.WriteLine("Использование: task09 <путь-к-библиотеке.dll>");
    return;
}

string assemblyPath = args[0];

if (!File.Exists(assemblyPath))
{
    Console.Error.WriteLine($"Файл не найден: {assemblyPath}");
    return;
}

Console.Write(MetadataInspector.Describe(assemblyPath));
