namespace UnitTestingPOC;

/// <summary>
/// Price calculation with discount logic - demonstrates complex business logic testing
/// </summary>
public class PriceCalculator
{
    public decimal CalculateTotal(decimal price, int quantity, decimal discountPercent = 0)
    {
        if (price < 0 || quantity < 0)
            throw new ArgumentException("Price and quantity must be non-negative");
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Discount must be 0-100");

        var subtotal = price * quantity;
        var discount = subtotal * (discountPercent / 100);
        return Math.Round(subtotal - discount, 2);
    }
}
