namespace Calculator.Core;

public static class Calculator
{
    public static decimal Add(decimal left, decimal right) => left + right;

    public static decimal Subtract(decimal left, decimal right) => left - right;

    public static decimal Divide(decimal left, decimal right) => left / right;

    public static decimal Multiply(decimal left, decimal right) => WithoutTrailingZeros(left * right);

    private static decimal WithoutTrailingZeros(decimal value) => value / 1.0000000000000000000000000000m;
}
