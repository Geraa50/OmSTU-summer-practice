using task17;

namespace task18tests;

public class SchedulerTests
{
    [Fact]
    public void RoundRobin_SelectsInFifoOrder()
    {
        var scheduler = new RoundRobinScheduler();
        var first = new ActionCommand(() => { });
        var second = new ActionCommand(() => { });
        scheduler.Add(first);
        scheduler.Add(second);

        Assert.True(scheduler.HasCommand());
        Assert.Same(first, scheduler.Select());
        Assert.Same(second, scheduler.Select());
        Assert.False(scheduler.HasCommand());
    }

    [Fact]
    public void Select_OnEmptyScheduler_Throws()
    {
        var scheduler = new RoundRobinScheduler();

        Assert.Throws<InvalidOperationException>(() => scheduler.Select());
    }

    [Fact]
    public void LongRunningCommand_RunsExactlyNTimes()
    {
        var scheduler = new RoundRobinScheduler();
        int count = 0;
        var command = new LongRunningCommand(new ActionCommand(() => count++), scheduler, 5);
        scheduler.Add(command);

        while (scheduler.HasCommand())
        {
            scheduler.Select().Execute();
        }

        Assert.Equal(5, count);
        Assert.True(command.IsCompleted);
    }

    [Fact]
    public void RoundRobin_InterleavesLongRunningCommands()
    {
        var scheduler = new RoundRobinScheduler();
        var log = new List<string>();
        scheduler.Add(new LongRunningCommand(new ActionCommand(() => log.Add("A")), scheduler, 3));
        scheduler.Add(new LongRunningCommand(new ActionCommand(() => log.Add("B")), scheduler, 3));

        while (scheduler.HasCommand())
        {
            scheduler.Select().Execute();
        }

        // Шаги двух команд чередуются, а не выполняются подряд.
        Assert.Equal(new[] { "A", "B", "A", "B", "A", "B" }, log);
    }

    [Fact]
    public void Server_RunsLongRunningCommandToCompletion()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        int count = 0;
        server.Post(new LongRunningCommand(new ActionCommand(() => Interlocked.Increment(ref count)), scheduler, 4));
        server.Post(new SoftStopCommand(server));

        server.Start();

        Assert.True(server.WaitFor(TimeSpan.FromSeconds(5)));
        Assert.Equal(4, count);
    }
}
