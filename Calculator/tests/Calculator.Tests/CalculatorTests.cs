using System.Globalization;

namespace Calculator.Tests;

public class CalculatorTests
{
    [Fact]
    public void Adds_two_numbers() => Assert.Equal(5m, Core.Calculator.Add(2m, 3m));

    [Fact]
    public void Subtracts_two_numbers() => Assert.Equal(-1m, Core.Calculator.Subtract(2m, 3m));

    [Fact]
    public void Divides_two_numbers_with_decimal_result() => Assert.Equal(2.5m, Core.Calculator.Divide(10m, 4m));

    [Fact]
    public void Divides_two_numbers_without_remainder() => Assert.Equal(3m, Core.Calculator.Divide(9m, 3m));

    [Fact]
    public void Refuses_to_divide_by_zero() =>
        Assert.Throws<DivideByZeroException>(() => Core.Calculator.Divide(5m, 0m));

    [Fact]
    public void Multiplies_two_whole_numbers() => Assert.Equal(42m, Core.Calculator.Multiply(6m, 7m));

    [Fact]
    public void Multiplies_a_decimal_number() => Assert.Equal(10m, Core.Calculator.Multiply(2.5m, 4m));

    [Theory]
    [InlineData("2.5", "4", "10")]
    [InlineData("1.5", "1.5", "2.25")]
    public void Multiplies_without_trailing_zeros(string left, string right, string expected) =>
        Assert.Equal(expected, Core.Calculator.Multiply(
            decimal.Parse(left, CultureInfo.InvariantCulture),
            decimal.Parse(right, CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture));

    [Fact]
    public void Refuses_to_multiply_beyond_the_largest_number() =>
        Assert.Throws<OverflowException>(() => Core.Calculator.Multiply(decimal.MaxValue, 2m));
}
