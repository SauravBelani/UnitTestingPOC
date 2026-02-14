using UnitTestingPOC;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Async/Await Testing
/// </summary>
public class AsyncServiceTests
{
    private readonly AsyncService _sut = new();

    [Fact]
    public async Task GetDataAsync_ReturnsExpectedString()
    {
        var result = await _sut.GetDataAsync();
        result.Should().Be("data");
    }

    [Fact]
    public async Task CalculateAsync_ReturnsSum()
    {
        var result = await _sut.CalculateAsync(3, 7);
        result.Should().Be(10);
    }

    [Fact]
    public async Task ThrowAsync_ThrowsInvalidOperationException()
    {
        var act = async () => await _sut.ThrowAsync();
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Async operation failed");
    }
}
