namespace task11;

/// <summary>
/// Контракт калькулятора, известный уже на этапе компиляции приложения.
/// Именно благодаря нему сгенерированный во время выполнения класс можно
/// вызывать напрямую, без рефлексии.
/// </summary>
public interface ICalculator
{
    int Add(int a, int b);
    int Minus(int a, int b);
    int Mul(int a, int b);
    int Div(int a, int b);
}
