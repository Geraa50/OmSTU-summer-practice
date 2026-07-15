using CommandLib;
using FileSystemCommands;

namespace task08tests;

public class FileSystemCommandsTests
{
    private static string CreateTempDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), "task08_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    [Fact]
    public void DirectorySizeCommand_SumsFileLengths()
    {
        string directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "test1.txt"), "Hello"); // 5 байт
            File.WriteAllText(Path.Combine(directory, "test2.txt"), "World"); // 5 байт

            var command = new DirectorySizeCommand(directory);
            command.Execute();

            Assert.Equal(10, command.TotalSize);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void DirectorySizeCommand_IncludesNestedDirectories()
    {
        string directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "root.txt"), "12345"); // 5 байт
            string nested = Path.Combine(directory, "nested");
            Directory.CreateDirectory(nested);
            File.WriteAllText(Path.Combine(nested, "inner.txt"), "1234567890"); // 10 байт

            var command = new DirectorySizeCommand(directory);
            command.Execute();

            Assert.Equal(15, command.TotalSize);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void FindFilesCommand_ReturnsOnlyMatchingFiles()
    {
        string directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "file1.txt"), "Text");
            File.WriteAllText(Path.Combine(directory, "file2.log"), "Log");
            File.WriteAllText(Path.Combine(directory, "file3.txt"), "Text");

            var command = new FindFilesCommand(directory, "*.txt");
            command.Execute();

            Assert.Equal(2, command.FoundFiles.Count);
            Assert.All(command.FoundFiles, path => Assert.EndsWith(".txt", path));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void FindFilesCommand_ReturnsEmpty_WhenNothingMatches()
    {
        string directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "only.log"), "Log");

            var command = new FindFilesCommand(directory, "*.txt");
            command.Execute();

            Assert.Empty(command.FoundFiles);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void Commands_AreInvokableThroughICommand()
    {
        string directory = CreateTempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "a.txt"), "abc");

            // Полиморфный вызов через интерфейс — так же, как это делает загрузчик.
            ICommand command = new FindFilesCommand(directory, "*.txt");
            command.Execute();

            Assert.IsType<FindFilesCommand>(command);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
