namespace ConsoleApp1_DevOps.Tests;

public class UnitTest1
{
    [Fact]
    public void AddNumbers_TwoPositiveNumbers_ReturnsSum()
    {
        int number1 = 1;
        int number2 = 2;
        int actual = Calculator.AddNumbers(number1, number2);
        int expected = 3;
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void AddNumbers_TwoNegativeNumbers_ReturnsSum()
    {
        int number1 = -1;
        int number2 = -2;
        int actual = Calculator.AddNumbers(number1, number2);
        int expected = -3;
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void AddNumbers_Zero_ReturnsSum()
    {
        int number1 = 1;
        int number2 = 0;
        int actual = Calculator.AddNumbers(number1, number2);
        int expected = 1;
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SubtractNumbers_TwoPositiveNumbers_ReturnsMinusOne()
    {
        int number1 = 1;
        int number2 = 2;
        int actual = Calculator.SubtractNumbers(number1, number2);
        int expected = -1;
        Assert.Equal(expected, actual);
    }
    [Fact]
    public void SubtractNumbers_TwoNegativeNumbers_ReturnsMinusOne()
    {
        int number1 = -2;
        int number2 = -1;
        int actual = Calculator.SubtractNumbers(number1, number2);
        int expected = -1;
        Assert.Equal(expected, actual);
    }
    [Fact]
    public void SubtractNumbers_Zero_ReturnsMinusOne()
    {
        int number1 = -1;
        int number2 = 0;
        int actual = Calculator.SubtractNumbers(number1, number2);
        int expected = -1;
        Assert.Equal(expected, actual);
    }
}