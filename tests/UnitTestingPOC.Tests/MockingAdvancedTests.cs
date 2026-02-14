using Moq;
using UnitTestingPOC;
using UnitTestingPOC.Models;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Advanced Mocking - Setup sequences, Callbacks, It.IsAny, ReturnsAsync
/// </summary>
public class MockingAdvancedTests
{
    [Fact]
    public async Task Mock_SetupSequence_ReturnsDifferentValuesOnEachCall()
    {
        var mock = new Mock<IRepository<Order>>();
        mock.SetupSequence(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Order { Id = 1 })
            .ReturnsAsync(new Order { Id = 2 })
            .ReturnsAsync((Order?)null);

        var repo = mock.Object;

        (await repo.GetByIdAsync(1))!.Id.Should().Be(1);
        (await repo.GetByIdAsync(1))!.Id.Should().Be(2);
        (await repo.GetByIdAsync(1)).Should().BeNull();
    }

    [Fact]
    public async Task Mock_SetupWithItIsAny_AcceptsAnyArgument()
    {
        var mock = new Mock<IRepository<Order>>();
        mock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Order { Id = 99 });

        var result = await mock.Object.GetByIdAsync(12345);
        result!.Id.Should().Be(99);
    }

    [Fact]
    public async Task Mock_Callback_CapturesInvocation()
    {
        var mock = new Mock<IEmailService>();
        string? capturedTo = null;
        string? capturedMessage = null;

        mock.Setup(e => e.SendConfirmationAsync(It.IsAny<string>(), It.IsAny<string>()))
            .Callback<string, string>((to, msg) =>
            {
                capturedTo = to;
                capturedMessage = msg;
            })
            .Returns(Task.CompletedTask);

        await mock.Object.SendConfirmationAsync("test@x.com", "Hello");

        capturedTo.Should().Be("test@x.com");
        capturedMessage.Should().Be("Hello");
    }
}
