using Xunit;

namespace CalculatorChallenge.Tests;

public class StringCalculatorTests
{
    [Fact]
    public void Add_EmptyString_ReturnsZero()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("");

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Add_SingleNumber_ReturnsThatNumber()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("20");

        // Assert
        Assert.Equal(20, result);
    }

    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("1,5000");

        // Assert
        Assert.Equal(5001, result);
    }

    [Fact]
    public void Add_TwoNumbersWithNegative_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("4,-3");

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void Add_InvalidNumber_TreatsAsZero()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("5,tytyt");

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_MissingNumber_TreatsAsZero()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add(",5");

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_MultipleNumbers_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("1,2,3,4,5,6,7,8,9,10,11,12");

        // Assert
        Assert.Equal(78, result);
    }

    [Fact]
    public void Add_NewlineDelimiter_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("1\n2\n3");

        // Assert
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_MixedDelimiters_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("1\n2,3");

        // Assert
        Assert.Equal(6, result);
    }
}
