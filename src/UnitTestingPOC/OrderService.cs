using UnitTestingPOC.Models;

namespace UnitTestingPOC;

/// <summary>
/// Service with dependencies - demonstrates mocking and dependency injection testing
/// </summary>
public class OrderService
{
    private readonly IRepository<Order> _orderRepository;
    private readonly IEmailService _emailService;

    public OrderService(IRepository<Order> orderRepository, IEmailService emailService)
    {
        _orderRepository = orderRepository;
        _emailService = emailService;
    }

    public async Task<Order?> GetOrderAsync(int orderId) => await _orderRepository.GetByIdAsync(orderId);

    public async Task<bool> PlaceOrderAsync(Order order)
    {
        await _orderRepository.AddAsync(order);
        await _emailService.SendConfirmationAsync(order.CustomerEmail, $"Order {order.Id} placed successfully");
        return true;
    }
}
