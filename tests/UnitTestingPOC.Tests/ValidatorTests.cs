using UnitTestingPOC;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Exception Testing, ArgumentValidation
/// </summary>
public class ValidatorTests
{
    private readonly Validator _sut = new();

    [Fact]
    public void ValidateAge_WhenAgeIsNegative_ThrowsArgumentOutOfRangeException()
    {
        var act = () => _sut.ValidateAge(-1);
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("age")
            .WithMessage("*negative*");
    }

    [Fact]
    public void ValidateAge_WhenAgeIsOver150_ThrowsArgumentOutOfRangeException()
    {
        var act = () => _sut.ValidateAge(151);
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("age");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    [InlineData(150)]
    public void ValidateAge_WhenAgeIsValid_DoesNotThrow(int age)
    {
        var act = () => _sut.ValidateAge(age);
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("test@example.com", true)]
    [InlineData("user@domain.co", true)]
    [InlineData("invalid", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("  ", false)]
    public void IsValidEmail_WithVariousInputs_ReturnsExpected(string? input, bool expected)
    {
        _sut.IsValidEmail(input).Should().Be(expected);
    }
}
