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
        var result = calculator.Add("1,999");

        // Assert
        Assert.Equal(1000, result);
    }

    [Fact]
    public void Add_NegativeNumber_ThrowsException()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => calculator.Add("4,-3"));
        Assert.Contains("Negatives not allowed: -3", exception.Message);
    }

    [Fact]
    public void Add_MultipleNegativeNumbers_ThrowsExceptionWithAllNegatives()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => calculator.Add("-1,2,-3,-5"));
        Assert.Contains("-1", exception.Message);
        Assert.Contains("-3", exception.Message);
        Assert.Contains("-5", exception.Message);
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

    [Fact]
    public void Add_NumberGreaterThan1000_TreatsAsZero()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("2,1001,6");

        // Assert
        Assert.Equal(8, result);
    }

    [Fact]
    public void Add_Number1000_IsValid()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("2,1000,6");

        // Assert
        Assert.Equal(1008, result);
    }

    [Fact]
    public void Add_CustomSingleCharDelimiter_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("//#\n2#5");

        // Assert
        Assert.Equal(7, result);
    }

    [Fact]
    public void Add_CustomSingleCharDelimiterWithInvalidNumber_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("//,\n2,ff,100");

        // Assert
        Assert.Equal(102, result);
    }

    [Fact]
    public void Add_CustomMultiCharDelimiter_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("//[***]\n11***22***33");

        // Assert
        Assert.Equal(66, result);
    }

    [Fact]
    public void Add_CustomLongDelimiter_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("//[abc]\n1abc2abc3");

        // Assert
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_MultipleCustomDelimiters_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("//[*][!!][r9r]\n11r9r22*hh*33!!44");

        // Assert
        Assert.Equal(110, result);
    }

    [Fact]
    public void Add_TwoCustomDelimiters_ReturnsSum()
    {
        // Arrange
        var calculator = new StringCalculator();

        // Act
        var result = calculator.Add("//[*][%]\n1*2%3");

        // Assert
        Assert.Equal(6, result);
    }
}
