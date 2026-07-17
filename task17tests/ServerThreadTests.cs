using task17;

namespace task17tests;

public class ServerThreadTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public void ExecutesPostedCommandsInOrder()
    {
        var server = new ServerThread();
        var log = new List<int>();
        server.Post(new ActionCommand(() => log.Add(1)));
        server.Post(new ActionCommand(() => log.Add(2)));
        server.Post(new SoftStopCommand(server));

        server.Start();

        Assert.True(server.WaitFor(Timeout));
        Assert.Equal(new[] { 1, 2 }, log);
    }

    [Fact]
    public void SoftStop_FinishesRemainingCommands_ThenStops()
    {
        var server = new ServerThread();
        int counter = 0;
        for (int i = 0; i < 3; i++)
        {
            server.Post(new ActionCommand(() => Interlocked.Increment(ref counter)));
        }
        server.Post(new SoftStopCommand(server));

        server.Start();

        Assert.True(server.WaitFor(Timeout));
        Assert.Equal(3, counter);
    }

    [Fact]
    public void HardStop_StopsImmediately_SkippingRemainingCommands()
    {
        var server = new ServerThread();
        int counter = 0;
        server.Post(new ActionCommand(() => Interlocked.Increment(ref counter)));
        server.Post(new HardStopCommand(server));
        server.Post(new ActionCommand(() => Interlocked.Increment(ref counter)));

        server.Start();

        Assert.True(server.WaitFor(Timeout));
        Assert.Equal(1, counter);
    }

    [Fact]
    public void HardStop_FromForeignThread_Throws()
    {
        var server = new ServerThread();
        var hardStop = new HardStopCommand(server);

        Assert.Throws<InvalidOperationException>(() => hardStop.Execute());
    }

    [Fact]
    public void SoftStop_FromForeignThread_Throws()
    {
        var server = new ServerThread();
        var softStop = new SoftStopCommand(server);

        Assert.Throws<InvalidOperationException>(() => softStop.Execute());
    }

    [Fact]
    public void ExceptionInCommand_GoesToHandler_AndServerKeepsRunning()
    {
        Exception? captured = null;
        var server = new ServerThread(exceptionHandler: (_, exception) => captured = exception);

        int counter = 0;
        server.Post(new ActionCommand(() => throw new InvalidOperationException("boom")));
        server.Post(new ActionCommand(() => Interlocked.Increment(ref counter)));
        server.Post(new SoftStopCommand(server));

        server.Start();

        Assert.True(server.WaitFor(Timeout));
        Assert.NotNull(captured);
        Assert.Equal(1, counter);
    }
}
