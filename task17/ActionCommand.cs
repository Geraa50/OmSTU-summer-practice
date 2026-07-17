namespace task17;

/// <summary>Простая команда-обёртка над произвольным действием.</summary>
public sealed class ActionCommand : ICommand
{
    private readonly Action action;

    public ActionCommand(Action action) => this.action = action;

    public void Execute() => action();
}
