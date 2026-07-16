namespace task14;

/// <summary>
/// Вычисление определённого интеграла методом трапеций. Отрезок делится на
/// части по числу потоков; каждый поток считает свою часть, а результаты
/// потокобезопасно складываются через Interlocked-операцию.
/// </summary>
public static class DefiniteIntegral
{
    /// <summary>
    /// Многопоточное вычисление интеграла функции <paramref name="function"/>
    /// на отрезке [<paramref name="a"/>, <paramref name="b"/>] с шагом
    /// <paramref name="step"/> в <paramref name="threadsNumber"/> потоков.
    /// </summary>
    public static double Solve(double a, double b, Func<double, double> function, double step, int threadsNumber)
    {
        if (threadsNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(threadsNumber), "Число потоков должно быть не меньше 1.");
        }

        var threads = new Thread[threadsNumber];
        double segmentWidth = (b - a) / threadsNumber;
        double total = 0.0;

        for (int i = 0; i < threadsNumber; i++)
        {
            int index = i;
            threads[i] = new Thread(() =>
            {
                double left = a + index * segmentWidth;
                double right = index == threadsNumber - 1 ? b : left + segmentWidth;
                double partial = IntegrateSegment(left, right, function, step);
                InterlockedAdd(ref total, partial);
            });
            threads[i].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        return total;
    }

    /// <summary>
    /// Однопоточная реализация — вообще без создания потоков. Нужна для
    /// честного сравнения производительности с многопоточной версией.
    /// </summary>
    public static double SolveSingleThread(double a, double b, Func<double, double> function, double step)
    {
        return IntegrateSegment(a, b, function, step);
    }

    private static double IntegrateSegment(double left, double right, Func<double, double> function, double step)
    {
        double sum = 0.0;

        for (double x = left; x < right; x += step)
        {
            double next = Math.Min(x + step, right);
            sum += 0.5 * (function(x) + function(next)) * (next - x);
        }

        return sum;
    }

    /// <summary>Потокобезопасное сложение double через Interlocked.CompareExchange.</summary>
    private static void InterlockedAdd(ref double location, double value)
    {
        double initial, computed;
        do
        {
            initial = location;
            computed = initial + value;
        }
        while (initial != Interlocked.CompareExchange(ref location, computed, initial));
    }
}
