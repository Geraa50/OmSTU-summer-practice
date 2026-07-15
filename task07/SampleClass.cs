namespace task07;

/// <summary>
/// Демонстрационный класс, размеченный пользовательскими атрибутами.
/// Именно его разбирает <see cref="ReflectionHelper"/>.
/// </summary>
[DisplayName("Пример класса")]
[Version(1, 0)]
public class SampleClass
{
    [DisplayName("Числовое свойство")]
    public int Number { get; set; }

    [DisplayName("Тестовый метод")]
    public void TestMethod()
    {
    }
}
