namespace SupermarketBilling;

public class EasyPaisaPayment : IPayment
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine("Selected payment method: EasyPaisa");
        Console.WriteLine($"Amount being paid: {StoreConfiguration.Currency} {amount:F2}");
        Console.WriteLine("EasyPaisa payment successful. Wallet transfer received.");
    }
}
