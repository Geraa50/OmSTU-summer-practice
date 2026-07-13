namespace task04;

/// <summary>Космический корабль игры «Космический бой».</summary>
public interface ISpaceship
{
    void MoveForward();       // Движение вперёд.
    void Rotate(int angle);   // Поворот на угол (в градусах).
    void Fire();              // Выстрел фотонной ракетой.
    int Speed { get; }        // Скорость корабля.
    int FirePower { get; }    // Мощность выстрела.
}

/// <summary>Крейсер: медленный, но с мощными ракетами.</summary>
public class Cruiser : ISpaceship
{
    public int Speed => 50;
    public int FirePower => 100;

    public void MoveForward() => Console.WriteLine($"Крейсер движется вперёд со скоростью {Speed}.");
    public void Rotate(int angle) => Console.WriteLine($"Крейсер поворачивает на {angle}°.");
    public void Fire() => Console.WriteLine($"Крейсер стреляет с мощностью {FirePower}.");
}

/// <summary>Истребитель: быстрый, но со слабыми ракетами.</summary>
public class Fighter : ISpaceship
{
    public int Speed => 100;
    public int FirePower => 37;

    public void MoveForward() => Console.WriteLine($"Истребитель движется вперёд со скоростью {Speed}.");
    public void Rotate(int angle) => Console.WriteLine($"Истребитель поворачивает на {angle}°.");
    public void Fire() => Console.WriteLine($"Истребитель стреляет с мощностью {FirePower}.");
}
