namespace SupermarketBilling;

public class ElectronicProduct : Product
{
    public ElectronicProduct(int productId, string name, decimal price, int stock)
        : base(productId, name, price, stock)
    {
    }

    public override decimal CalculateFinalPrice()
    {
        // Electronics receive a 10% discount.
        return decimal.Round(Price * 0.90m, 2, MidpointRounding.AwayFromZero);
    }
}
