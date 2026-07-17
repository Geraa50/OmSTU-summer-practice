namespace task17;

/// <summary>
/// Длительная операция: чтобы выполнить всю работу, метод Execute нужно
/// вызвать несколько раз. После каждого шага, если работа не закончена,
/// команда возвращает себя в планировщик, уступая очередь остальным.
/// </summary>
public sealed class LongRunningCommand : ICommand
{
    private readonly ICommand step;
    private readonly IScheduler scheduler;
    private readonly int totalRuns;

    public int CompletedRuns { get; private set; }

    public bool IsCompleted => CompletedRuns >= totalRuns;

    public LongRunningCommand(ICommand step, IScheduler scheduler, int totalRuns)
    {
        this.step = step;
        this.scheduler = scheduler;
        this.totalRuns = totalRuns;
    }

    public void Execute()
    {
        if (IsCompleted)
        {
            return;
        }

        step.Execute();
        CompletedRuns++;

        if (!IsCompleted)
        {
            scheduler.Add(this); // ещё не закончили — встаём в конец очереди планировщика
        }
    }
}
