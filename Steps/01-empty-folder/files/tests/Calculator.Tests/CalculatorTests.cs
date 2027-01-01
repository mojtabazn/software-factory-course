namespace Calculator.Tests;

public class CalculatorTests
{
    [Fact]
    public void Adds_two_numbers() => Assert.Equal(5m, Core.Calculator.Add(2m, 3m));

    [Fact]
    public void Subtracts_two_numbers() => Assert.Equal(-1m, Core.Calculator.Subtract(2m, 3m));
}
