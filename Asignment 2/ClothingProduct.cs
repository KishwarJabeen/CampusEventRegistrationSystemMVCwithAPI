namespace SupermarketBilling;

public class ClothingProduct : Product
{
    public ClothingProduct(int productId, string name, decimal price, int stock)
        : base(productId, name, price, stock)
    {
    }

    public override decimal CalculateFinalPrice()
    {
        // Clothing receives a 5% discount.
        return decimal.Round(Price * 0.95m, 2, MidpointRounding.AwayFromZero);
    }
}
