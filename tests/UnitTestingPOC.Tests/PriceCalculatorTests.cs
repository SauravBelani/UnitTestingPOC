using UnitTestingPOC;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Business Logic Testing, Edge Cases, Exception Handling
/// </summary>
public class PriceCalculatorTests
{
    private readonly PriceCalculator _sut = new();

    [Fact]
    public void CalculateTotal_WithoutDiscount_ReturnsCorrectTotal()
    {
        _sut.CalculateTotal(10m, 3).Should().Be(30m);
    }

    [Theory]
    [InlineData(10, 2, 0, 20)]
    [InlineData(100, 1, 10, 90)]
    [InlineData(50, 4, 25, 150)]
    public void CalculateTotal_WithVariousInputs_ReturnsCorrectTotal(decimal price, int qty, decimal discount, decimal expected)
    {
        _sut.CalculateTotal(price, qty, discount).Should().Be(expected);
    }

    [Fact]
    public void CalculateTotal_WhenPriceIsNegative_ThrowsArgumentException()
    {
        var act = () => _sut.CalculateTotal(-10, 1);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CalculateTotal_WhenQuantityIsNegative_ThrowsArgumentException()
    {
        var act = () => _sut.CalculateTotal(10, -1);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CalculateTotal_WhenDiscountOver100_ThrowsArgumentOutOfRangeException()
    {
        var act = () => _sut.CalculateTotal(10, 1, 101);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
