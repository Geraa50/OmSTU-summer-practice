namespace task17;

/// <summary>
/// Останавливает поток сервера после того, как будут выполнены все оставшиеся
/// команды. Успешно выполняется только в том потоке, который должна остановить,
/// иначе бросает исключение.
/// </summary>
public sealed class SoftStopCommand : ICommand
{
    private readonly ServerThread server;

    public SoftStopCommand(ServerThread server) => this.server = server;

    public void Execute()
    {
        if (!server.IsServerThread)
        {
            throw new InvalidOperationException("SoftStop может выполняться только в потоке своего сервера.");
        }

        server.ApplySoftStop();
    }
}
