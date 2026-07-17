namespace task17;

/// <summary>
/// Операция, которую умеет выполнять сервер. Классы, реализующие этот
/// интерфейс, называются командами.
/// </summary>
public interface ICommand
{
    void Execute();
}
