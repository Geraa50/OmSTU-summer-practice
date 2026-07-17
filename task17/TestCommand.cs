namespace task17;

/// <summary>
/// Демонстрационная команда: при каждом вызове Execute увеличивает счётчик
/// и печатает номер экземпляра вместе с номером вызова.
/// </summary>
public sealed class TestCommand : ICommand
{
    private readonly int id;
    private readonly TextWriter output;

    public int Counter { get; private set; }

    public TestCommand(int id, TextWriter? output = null)
    {
        this.id = id;
        this.output = output ?? Console.Out;
    }

    public void Execute()
    {
        Counter++;
        output.WriteLine($"Поток {id} вызов {Counter}");
    }
}
