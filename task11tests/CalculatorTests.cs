using task11;

namespace task11tests;

public class CalculatorTests
{
    // Класс Calculator генерируется и компилируется во время выполнения теста.
    private readonly ICalculator calculator = CalculatorFactory.CreateCalculator();

    [Fact]
    public void Add_ReturnsSum()
    {
        Assert.Equal(7, calculator.Add(3, 4));
    }

    [Fact]
    public void Minus_ReturnsDifference()
    {
        Assert.Equal(11, calculator.Minus(20, 9));
    }

    [Fact]
    public void Mul_ReturnsProduct()
    {
        Assert.Equal(42, calculator.Mul(6, 7));
    }

    [Fact]
    public void Div_ReturnsQuotient()
    {
        Assert.Equal(5, calculator.Div(40, 8));
    }

    [Fact]
    public void CreateCalculator_ReturnsImplementationOfICalculator()
    {
        var generated = CalculatorFactory.CreateCalculator();

        Assert.IsAssignableFrom<ICalculator>(generated);
    }

    [Fact]
    public void Div_ByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => calculator.Div(1, 0));
    }
}
