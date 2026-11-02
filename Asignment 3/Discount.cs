namespace SupermarketBilling;

// Step 1: An abstract class provides a common structure for discounts.
// We cannot create an object of Discount directly.
public abstract class Discount
{
    public string DiscountName { get; }

    protected Discount(string discountName)
    {
        DiscountName = discountName;
    }

    // Each derived class must provide its own calculation.
    // This method returns the discount amount, not the final bill amount.
    public abstract decimal CalculateDiscount(decimal amount);
}
