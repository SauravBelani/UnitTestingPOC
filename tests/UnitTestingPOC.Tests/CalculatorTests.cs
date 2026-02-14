using UnitTestingPOC;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Basic Unit Tests, [Fact] attribute, Assertions, Arrange-Act-Assert pattern
/// </summary>
public class CalculatorTests
{
    private readonly Calculator _sut = new();

    [Fact]
    public void Add_WhenGivenTwoNumbers_ReturnsSum()
    {
        // Arrange
        var a = 5;
        var b = 3;

        // Act
        var result = _sut.Add(a, b);

        // Assert
        Assert.Equal(8, result);
    }

    [Fact]
    public void Add_WhenGivenTwoNumbers_ReturnsSum_FluentAssertions()
    {
        _sut.Add(5, 3).Should().Be(8);
    }

    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    public void Add_WithVariousInputs_ReturnsCorrectSum(int a, int b, int expected)
    {
        var result = _sut.Add(a, b);
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(10, 3, 7)]
    [InlineData(0, 0, 0)]
    [InlineData(-5, -3, -2)]
    public void Subtract_WithVariousInputs_ReturnsCorrectDifference(int a, int b, int expected)
    {
        _sut.Subtract(a, b).Should().Be(expected);
    }

    [Fact]
    public void Multiply_WhenGivenTwoNumbers_ReturnsProduct()
    {
        _sut.Multiply(4, 5).Should().Be(20);
    }

    [Fact]
    public void Divide_WhenDividingByZero_ThrowsDivideByZeroException()
    {
        var act = () => _sut.Divide(10, 0);
        act.Should().Throw<DivideByZeroException>()
            .WithMessage("Cannot divide by zero");
    }

    [Theory]
    [InlineData(10, 2, 5)]
    [InlineData(9, 3, 3)]
    public void Divide_WhenDividingByNonZero_ReturnsQuotient(int a, int b, int expected)
    {
        _sut.Divide(a, b).Should().Be(expected);
    }
}
