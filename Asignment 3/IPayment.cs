namespace SupermarketBilling;

// Step 1: Every payment class must implement this method.
public interface IPayment
{
    void ProcessPayment(decimal amount);
}
