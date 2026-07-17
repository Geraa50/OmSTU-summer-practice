namespace task17;

/// <summary>
/// Планировщик с циклической стратегией (Round Robin): команды выбираются
/// в порядке очереди, а длительная команда, вернувшись после своего шага
/// в конец, уступает очередь остальным. Так обеспечивается справедливость
/// в слабом смысле.
/// </summary>
public sealed class RoundRobinScheduler : IScheduler
{
    private readonly Queue<ICommand> commands = new();

    public bool HasCommand() => commands.Count > 0;

    public void Add(ICommand command) => commands.Enqueue(command);

    public ICommand Select()
    {
        if (commands.Count == 0)
        {
            throw new InvalidOperationException("Планировщик пуст, выбирать нечего.");
        }

        return commands.Dequeue();
    }
}
