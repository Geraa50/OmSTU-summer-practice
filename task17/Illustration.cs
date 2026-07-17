namespace task17;

/// <summary>
/// Иллюстрация к задаче 19: пять длительных команд, каждая из которых должна
/// выполниться три раза. Команды крутятся в одном потоке псевдопараллельно
/// (Round Robin), после чего поток жёстко останавливается.
/// </summary>
public static class Illustration
{
    public static string Run(int commandCount = 5, int runsEach = 3)
    {
        var writer = new StringWriter();
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);

        var commands = new List<TestCommand>();
        for (int id = 1; id <= commandCount; id++)
        {
            var command = new TestCommand(id, writer);
            commands.Add(command);
            server.Post(new LongRunningCommand(command, scheduler, runsEach));
        }

        server.Start();

        // Ждём, пока каждая команда отработает нужное число раз...
        while (commands.Any(command => command.Counter < runsEach))
        {
            Thread.Sleep(1);
        }

        // ...после чего жёстко останавливаем поток сервера.
        server.Post(new HardStopCommand(server));
        server.WaitFor(TimeSpan.FromSeconds(5));

        return writer.ToString();
    }
}
