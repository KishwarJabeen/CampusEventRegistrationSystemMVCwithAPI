namespace SupermarketBilling;

// Task 3: Shared store settings, accessed through the class name.
public static class StoreConfiguration
{
    public static string StoreName { get; } = "City Mart";
    // Sample address and tax percentage for this assignment.
    public static string StoreAddress { get; } = "Main Road, Karachi";
    public static decimal TaxPercentage { get; } = 5m;
    public static string Currency { get; } = "Rs.";

    public static decimal CalculateTax(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        decimal taxAmount = amount * (TaxPercentage / 100m);
        return decimal.Round(taxAmount, 2, MidpointRounding.AwayFromZero);
    }
}
