namespace task17;

/// <summary>
/// Планировщик длительных операций: хранит команды, требующие нескольких
/// вызовов Execute, и выбирает следующую на исполнение.
/// </summary>
public interface IScheduler
{
    bool HasCommand();
    ICommand Select();
    void Add(ICommand command);
}
