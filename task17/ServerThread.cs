using System.Collections.Concurrent;

namespace task17;

/// <summary>
/// Поток обработки команд. Новые команды принимаются извне в потокобезопасную
/// очередь, а выполняются в отдельном потоке через планировщик, что позволяет
/// чередовать длительные операции. Простаивая (нет ни новых команд, ни работы
/// в планировщике), поток блокируется и не тратит процессорное время.
/// </summary>
public sealed class ServerThread
{
    private readonly BlockingCollection<ICommand> inbox = new();
    private readonly IScheduler scheduler;
    private readonly Thread worker;
    private readonly Action<ICommand, Exception>? onException;

    private volatile bool hardStopRequested;
    private volatile bool softStopRequested;
    private int workerThreadId;

    public ServerThread(IScheduler? scheduler = null, Action<ICommand, Exception>? exceptionHandler = null)
    {
        this.scheduler = scheduler ?? new RoundRobinScheduler();
        onException = exceptionHandler;
        worker = new Thread(Run) { IsBackground = true, Name = "ServerThread" };
    }

    public void Start() => worker.Start();

    /// <summary>Поставить команду в очередь сервера (можно из любого потока).</summary>
    public void Post(ICommand command) => inbox.Add(command);

    /// <summary>Дождаться завершения потока сервера.</summary>
    public void Wait() => worker.Join();

    /// <summary>Дождаться завершения потока не дольше указанного времени.</summary>
    public bool WaitFor(TimeSpan timeout) => worker.Join(timeout);

    /// <summary>Истина, если текущий код исполняется в потоке самого сервера.</summary>
    public bool IsServerThread => Environment.CurrentManagedThreadId == workerThreadId;

    internal void ApplyHardStop() => hardStopRequested = true;

    internal void ApplySoftStop() => softStopRequested = true;

    private void Run()
    {
        workerThreadId = Environment.CurrentManagedThreadId;

        while (!hardStopRequested)
        {
            DrainInbox();

            if (!scheduler.HasCommand())
            {
                if (softStopRequested)
                {
                    break; // мягкая остановка: незавершённой работы не осталось
                }

                if (!WaitForNextCommand())
                {
                    break; // очередь закрыта и пуста
                }

                continue;
            }

            ICommand command = scheduler.Select();
            try
            {
                command.Execute();
            }
            catch (Exception exception)
            {
                onException?.Invoke(command, exception);
            }
        }
    }

    // Переносит все накопившиеся новые команды из очереди в планировщик,
    // не блокируясь: при наличии работы поток не должен засыпать.
    private void DrainInbox()
    {
        while (inbox.TryTake(out ICommand? command))
        {
            scheduler.Add(command);
        }
    }

    // Планировщик пуст: блокирующе ждём новую команду, чтобы не тратить
    // процессор в холостом цикле. Возвращает false, если ждать больше нечего.
    private bool WaitForNextCommand()
    {
        try
        {
            ICommand command = inbox.Take();
            scheduler.Add(command);
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }
}
