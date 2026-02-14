using UnitTestingPOC;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Parameterized Tests, [Theory], [MemberData], Testing Static Methods
/// </summary>
public class StringHelperTests
{
    [Theory]
    [InlineData("radar", true)]
    [InlineData("A man a plan a canal Panama", true)]
    [InlineData("hello", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("a", true)]
    [InlineData("RaceCar", true)]
    public void IsPalindrome_WithVariousInputs_ReturnsExpected(string input, bool expected)
    {
        StringHelper.IsPalindrome(input).Should().Be(expected);
    }

    [Theory]
    [InlineData("hello", "olleh")]
    [InlineData("", "")]
    [InlineData("a", "a")]
    public void Reverse_WithVariousInputs_ReturnsReversedString(string input, string expected)
    {
        StringHelper.Reverse(input).Should().Be(expected);
    }

    [Fact]
    public void Reverse_WhenInputIsNull_ReturnsEmptyString()
    {
        StringHelper.Reverse(null!).Should().Be(string.Empty);
    }

    public static IEnumerable<object[]> WordCountData =>
    [
        ["one two three", 3],
        ["single", 1],
        ["", 0],
        ["  multiple   spaces  ", 2],
    ];

    [Theory]
    [MemberData(nameof(WordCountData))]
    public void WordCount_WithVariousInputs_ReturnsCorrectCount(string input, int expected)
    {
        StringHelper.WordCount(input).Should().Be(expected);
    }
}
