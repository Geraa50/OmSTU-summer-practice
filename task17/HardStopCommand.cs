namespace task17;

/// <summary>
/// Немедленно останавливает поток сервера, даже если в очереди и планировщике
/// остались невыполненные команды. Успешно выполняется только в том потоке,
/// который должна остановить, иначе бросает исключение.
/// </summary>
public sealed class HardStopCommand : ICommand
{
    private readonly ServerThread server;

    public HardStopCommand(ServerThread server) => this.server = server;

    public void Execute()
    {
        if (!server.IsServerThread)
        {
            throw new InvalidOperationException("HardStop может выполняться только в потоке своего сервера.");
        }

        server.ApplyHardStop();
    }
}
