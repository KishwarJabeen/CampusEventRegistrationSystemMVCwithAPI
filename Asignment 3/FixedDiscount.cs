namespace SupermarketBilling;

// Step 3: Apply a fixed discount without exceeding the bill amount.
public class FixedDiscount : Discount
{
    public decimal FixedAmount { get; }

    public FixedDiscount(decimal fixedAmount)
        : base("Fixed Discount")
    {
        ArgumentOutOfRangeException.ThrowIfNegative(fixedAmount);
        FixedAmount = fixedAmount;
    }

    public override decimal CalculateDiscount(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        return Math.Min(FixedAmount, amount);
    }
}
