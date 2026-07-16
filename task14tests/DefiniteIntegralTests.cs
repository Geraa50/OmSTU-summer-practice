using task14;

namespace task14tests;

public class DefiniteIntegralTests
{
    private static readonly Func<double, double> Linear = x => x;
    private static readonly Func<double, double> Sin = Math.Sin;
    private static readonly Func<double, double> Square = x => x * x;

    [Fact]
    public void Linear_SymmetricInterval_IsZero()
    {
        Assert.Equal(0, DefiniteIntegral.Solve(-1, 1, Linear, 1e-4, 2), 1e-4);
    }

    [Fact]
    public void Sin_SymmetricInterval_IsZero()
    {
        Assert.Equal(0, DefiniteIntegral.Solve(-1, 1, Sin, 1e-5, 8), 1e-4);
    }

    [Fact]
    public void Linear_ZeroToFive_IsTwelvePointFive()
    {
        // Интеграл x на [0, 5] равен 12.5 (метод трапеций для прямой точен).
        Assert.Equal(12.5, DefiniteIntegral.Solve(0, 5, Linear, 1e-6, 8), 1e-5);
    }

    [Fact]
    public void Square_ZeroToThree_IsNine()
    {
        // Интеграл x^2 на [0, 3] равен 9.
        Assert.Equal(9.0, DefiniteIntegral.Solve(0, 3, Square, 1e-6, 4), 1e-4);
    }

    [Fact]
    public void SingleThread_MatchesMultiThread()
    {
        double multi = DefiniteIntegral.Solve(0, 5, Square, 1e-5, 8);
        double single = DefiniteIntegral.SolveSingleThread(0, 5, Square, 1e-5);

        Assert.Equal(single, multi, 1e-4);
    }

    [Fact]
    public void ThreadCount_DoesNotChangeResult()
    {
        double twoThreads = DefiniteIntegral.Solve(0, 10, Square, 1e-5, 2);
        double sixteenThreads = DefiniteIntegral.Solve(0, 10, Square, 1e-5, 16);

        Assert.Equal(twoThreads, sixteenThreads, 1e-4);
    }
}
