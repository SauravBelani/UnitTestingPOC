using UnitTestingPOC;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Test Fixtures, Constructor for Setup, IDisposable for Teardown
/// </summary>
public class TestFixtureTests : IDisposable
{
    private readonly Calculator _calculator;
    private bool _disposed;

    public TestFixtureTests()
    {
        // Setup: runs before each test
        _calculator = new Calculator();
    }

    public void Dispose()
    {
        // Teardown: runs after each test
        if (!_disposed)
        {
            _disposed = true;
            // Clean up resources if any
        }
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void Fixture_CalculatorIsInitialized()
    {
        _calculator.Add(1, 2).Should().Be(3);
    }

    [Fact]
    public void Fixture_EachTestGetsFreshInstance()
    {
        // xUnit creates new instance per test - constructor runs for each
        _calculator.Should().NotBeNull();
    }
}

/// <summary>
/// Topic: ClassData for complex test data
/// </summary>
public class CalculatorTestData : TheoryData<int, int, int>
{
    public CalculatorTestData()
    {
        Add(1, 1, 2);
        Add(2, 3, 5);
        Add(10, -5, 5);
    }
}

public class CalculatorWithClassDataTests
{
    [Theory]
    [ClassData(typeof(CalculatorTestData))]
    public void Add_WithClassData_ReturnsExpected(int a, int b, int expected)
    {
        var calc = new Calculator();
        calc.Add(a, b).Should().Be(expected);
    }
}
