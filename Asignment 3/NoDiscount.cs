namespace SupermarketBilling;

// Step 4: No discount means the discount amount is zero.
public class NoDiscount : Discount
{
    public NoDiscount() : base("No Discount")
    {
    }

    public override decimal CalculateDiscount(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        return 0m;
    }
}
