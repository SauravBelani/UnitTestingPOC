using UnitTestingPOC;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Test Attributes - [Fact], [Theory], [Trait], [Skip]
/// </summary>
public class TestAttributesTests
{
    [Fact]
    public void Fact_RunsSingleTest()
    {
        new Calculator().Add(1, 1).Should().Be(2);
    }

    [Fact(Skip = "Demonstrating skip - remove Skip to run")]
    public void Fact_WithSkip_DoesNotRun()
    {
        Assert.Fail("This should not run");
    }

    [Trait("Category", "Fast")]
    [Fact]
    public void Fact_WithTrait_CanBeFiltered()
    {
        new Calculator().Multiply(3, 4).Should().Be(12);
    }

    [Trait("Priority", "High")]
    [Fact]
    public void Fact_WithPriorityTrait_CanBeFiltered()
    {
        new Calculator().Subtract(10, 3).Should().Be(7);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Theory_RunsMultipleTimes_PerInlineData(int value)
    {
        new Calculator().Add(value, 0).Should().Be(value);
    }
}
