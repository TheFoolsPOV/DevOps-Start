namespace ConsoleApp1_DevOps.Tests;

public class UnitTest1
{
    [Fact]
    public void AddNumbers_TwoPositiveNumbers_ReturnsSum()
    {
        int number1 = 1;
        int number2 = 2;
        int actual = Calculator.AddNumbers(number1, number2);
        int expected = 4;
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
}