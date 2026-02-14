using Moq;
using UnitTestingPOC;
using UnitTestingPOC.Models;
using FluentAssertions;

namespace UnitTestingPOC.Tests;

/// <summary>
/// Topic: Mocking with Moq, Dependency Injection Testing, Verify
/// </summary>
public class OrderServiceTests
{
    private readonly Mock<IRepository<Order>> _orderRepoMock;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _orderRepoMock = new Mock<IRepository<Order>>();
        _emailServiceMock = new Mock<IEmailService>();
        _sut = new OrderService(_orderRepoMock.Object, _emailServiceMock.Object);
    }

    [Fact]
    public async Task GetOrderAsync_WhenOrderExists_ReturnsOrder()
    {
        // Arrange
        var order = new Order { Id = 1, CustomerEmail = "test@test.com", TotalAmount = 99.99m };
        _orderRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);

        // Act
        var result = await _sut.GetOrderAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.CustomerEmail.Should().Be("test@test.com");
    }

    [Fact]
    public async Task GetOrderAsync_WhenOrderDoesNotExist_ReturnsNull()
    {
        _orderRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Order?)null);

        var result = await _sut.GetOrderAsync(999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task PlaceOrderAsync_WhenOrderPlaced_CallsRepositoryAdd()
    {
        var order = new Order { Id = 1, CustomerEmail = "buyer@shop.com", TotalAmount = 50m };

        await _sut.PlaceOrderAsync(order);

        _orderRepoMock.Verify(r => r.AddAsync(order), Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_WhenOrderPlaced_SendsConfirmationEmail()
    {
        var order = new Order { Id = 1, CustomerEmail = "buyer@shop.com", TotalAmount = 50m };

        await _sut.PlaceOrderAsync(order);

        _emailServiceMock.Verify(
            e => e.SendConfirmationAsync("buyer@shop.com", "Order 1 placed successfully"),
            Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_ReturnsTrue()
    {
        var order = new Order { Id = 1, CustomerEmail = "b@b.com", TotalAmount = 10m };

        var result = await _sut.PlaceOrderAsync(order);

        result.Should().BeTrue();
    }
}
