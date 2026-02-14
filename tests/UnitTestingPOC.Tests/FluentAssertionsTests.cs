using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: FluentAssertions - Rich assertion library
/// </summary>
public class FluentAssertionsTests
{
    [Fact]
    public void FluentAssertions_CollectionAssertions()
    {
        var numbers = new[] { 1, 2, 3 };
        numbers.Should().HaveCount(3);
        numbers.Should().Contain(2);
        numbers.Should().BeInAscendingOrder();
    }

    [Fact]
    public void FluentAssertions_StringAssertions()
    {
        var text = "Hello World";
        text.Should().StartWith("Hello");
        text.Should().EndWith("World");
        text.Should().Contain("o");
    }

    [Fact]
    public void FluentAssertions_ObjectAssertions()
    {
        var obj = new { Name = "Test", Value = 42 };
        obj.Should().NotBeNull();
        obj.Name.Should().Be("Test");
    }

    [Fact]
    public void FluentAssertions_NullableAssertions()
    {
        int? value = 5;
        value.Should().HaveValue();
        value.Should().Be(5);

        int? empty = null;
        empty.Should().BeNull();
    }
}
