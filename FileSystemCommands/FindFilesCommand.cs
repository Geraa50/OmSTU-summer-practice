using CommandLib;

namespace FileSystemCommands;

/// <summary>
/// Ищет в каталоге все файлы, удовлетворяющие маске. Каталог и маска
/// передаются через конструктор.
/// </summary>
public sealed class FindFilesCommand : ICommand
{
    private readonly string directoryPath;
    private readonly string searchMask;

    /// <summary>Файлы, найденные при последнем вызове <see cref="Execute"/>.</summary>
    public IReadOnlyList<string> FoundFiles { get; private set; } = Array.Empty<string>();

    public FindFilesCommand(string directoryPath, string searchMask)
    {
        this.directoryPath = directoryPath;
        this.searchMask = searchMask;
    }

    public void Execute()
    {
        FoundFiles = Directory.GetFiles(directoryPath, searchMask);
        Console.WriteLine($"По маске \"{searchMask}\" в \"{directoryPath}\" найдено файлов: {FoundFiles.Count}");

        foreach (var file in FoundFiles)
        {
            Console.WriteLine($"  {file}");
        }
    }
}
