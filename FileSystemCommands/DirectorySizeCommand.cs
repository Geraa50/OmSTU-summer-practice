using CommandLib;

namespace FileSystemCommands;

/// <summary>
/// Вычисляет суммарный размер каталога (с учётом вложенных подкаталогов).
/// Путь к каталогу передаётся через конструктор.
/// </summary>
public sealed class DirectorySizeCommand : ICommand
{
    private readonly string directoryPath;

    /// <summary>Результат последнего вызова <see cref="Execute"/>, в байтах.</summary>
    public long TotalSize { get; private set; }

    public DirectorySizeCommand(string directoryPath)
    {
        this.directoryPath = directoryPath;
    }

    public void Execute()
    {
        TotalSize = CalculateSize(new DirectoryInfo(directoryPath));
        Console.WriteLine($"Размер каталога \"{directoryPath}\": {TotalSize} байт");
    }

    private static long CalculateSize(DirectoryInfo directory)
    {
        long size = 0;

        foreach (var file in directory.EnumerateFiles())
        {
            size += file.Length;
        }

        foreach (var subDirectory in directory.EnumerateDirectories())
        {
            size += CalculateSize(subDirectory);
        }

        return size;
    }
}
