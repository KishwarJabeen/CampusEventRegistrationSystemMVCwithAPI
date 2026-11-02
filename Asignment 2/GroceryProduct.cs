namespace SupermarketBilling;

public class GroceryProduct : Product
{
    public GroceryProduct(int productId, string name, decimal price, int stock)
        : base(productId, name, price, stock)
    {
    }

    public override decimal CalculateFinalPrice()
    {
        // Groceries have no discount.
        return Price;
    }
}
