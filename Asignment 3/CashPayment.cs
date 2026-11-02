namespace SupermarketBilling;

// Step 2: Implement the interface for cash payments.
public class CashPayment : IPayment
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine("Selected payment method: Cash");
        Console.WriteLine($"Amount being paid: {StoreConfiguration.Currency} {amount:F2}");
        Console.WriteLine("Cash payment successful. Cash received.");
    }
}
