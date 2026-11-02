namespace SupermarketBilling;

// Step 2: Calculate a discount using a percentage of the bill.
public class PercentageDiscount : Discount
{
    public decimal Percentage { get; }

    public PercentageDiscount(decimal percentage)
        : base("Percentage Discount")
    {
        if (percentage < 0 || percentage > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage must be between 0 and 100.");
        }

        Percentage = percentage;
    }

    public override decimal CalculateDiscount(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        return decimal.Round(amount * (Percentage / 100m), 2, MidpointRounding.AwayFromZero);
    }
}
