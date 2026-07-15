using System.Reflection;
using CommandLib;

// Консольное приложение подгружает библиотеку с командами во время выполнения
// (Assembly.LoadFrom), создаёт экземпляры команд и выполняет их через общий
// интерфейс ICommand — сам вызов Execute() идёт уже без рефлексии.

string libraryPath = args.Length > 0
    ? args[0]
    : Path.Combine(AppContext.BaseDirectory, "FileSystemCommands.dll");

string targetDirectory = args.Length > 1 ? args[1] : Directory.GetCurrentDirectory();
string searchMask = args.Length > 2 ? args[2] : "*.dll";

if (!File.Exists(libraryPath))
{
    Console.Error.WriteLine($"Библиотека не найдена: {libraryPath}");
    return;
}

Assembly commandsAssembly = Assembly.LoadFrom(libraryPath);

ICommand directorySize = CreateCommand(commandsAssembly, "FileSystemCommands.DirectorySizeCommand", targetDirectory);
directorySize.Execute();

ICommand findFiles = CreateCommand(commandsAssembly, "FileSystemCommands.FindFilesCommand", targetDirectory, searchMask);
findFiles.Execute();

static ICommand CreateCommand(Assembly assembly, string typeName, params object[] constructorArguments)
{
    Type commandType = assembly.GetType(typeName)
        ?? throw new InvalidOperationException($"Тип {typeName} не найден в загруженной сборке.");

    object instance = Activator.CreateInstance(commandType, constructorArguments)
        ?? throw new InvalidOperationException($"Не удалось создать экземпляр {typeName}.");

    return (ICommand)instance;
}
