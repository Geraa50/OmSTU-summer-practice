using task17;

namespace task19tests;

public class LongRunningTests
{
    [Fact]
    public void TestCommand_PrintsIdAndCallNumber()
    {
        var writer = new StringWriter();
        var command = new TestCommand(7, writer);

        command.Execute();
        command.Execute();

        string text = writer.ToString();
        Assert.Contains("Поток 7 вызов 1", text);
        Assert.Contains("Поток 7 вызов 2", text);
    }

    [Fact]
    public void FiveCommands_EachRunThreeTimes_ThenHardStop()
    {
        string output = Illustration.Run(commandCount: 5, runsEach: 3);

        // Каждый из пяти экземпляров отметился ровно тремя вызовами.
        for (int id = 1; id <= 5; id++)
        {
            Assert.Contains($"Поток {id} вызов 1", output);
            Assert.Contains($"Поток {id} вызов 2", output);
            Assert.Contains($"Поток {id} вызов 3", output);
        }

        string[] lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(15, lines.Length); // 5 команд по 3 вызова
    }

    [Fact]
    public void HardStop_InterruptsLongRunningCommand()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        int steps = 0;
        // Длительная команда на 1000 шагов, каждый шаг — небольшая задержка.
        server.Post(new LongRunningCommand(
            new ActionCommand(() => { Thread.Sleep(1); Interlocked.Increment(ref steps); }),
            scheduler,
            1000));

        server.Start();
        Thread.Sleep(30);
        server.Post(new HardStopCommand(server));
        server.WaitFor(TimeSpan.FromSeconds(5));

        Assert.True(steps < 1000); // прервали, не дав закончить все шаги
    }
}
