namespace SupermarketBilling;

public class JazzCashPayment : IPayment
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine("Selected payment method: JazzCash");
        Console.WriteLine($"Amount being paid: {StoreConfiguration.Currency} {amount:F2}");
        Console.WriteLine("JazzCash payment successful. Wallet transfer received.");
    }
}
