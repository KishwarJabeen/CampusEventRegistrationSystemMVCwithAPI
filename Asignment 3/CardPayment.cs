namespace SupermarketBilling;

public class CardPayment : IPayment
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine("Selected payment method: Card");
        Console.WriteLine($"Amount being paid: {StoreConfiguration.Currency} {amount:F2}");
        Console.WriteLine("Card payment successful. Card transaction approved.");
    }
}
