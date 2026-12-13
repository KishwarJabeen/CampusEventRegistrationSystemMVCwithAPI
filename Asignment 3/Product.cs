namespace SupermarketBilling;

public class Product
{
    // Private fields store the actual values.
    private decimal price;
    private int stock;

    public int ProductId { get; }
    public string Name { get; }

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Price), "Price cannot be negative.");
            }

            price = value;
        }
    }

    public int Stock
    {
        get { return stock; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Stock), "Stock cannot be negative.");
            }

            stock = value;
        }
    }

  
    public Product(int productId, string name, decimal price, int stock)
    {
        ProductId = productId;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public bool ReduceStock(int quantity)
    {
        // Only a positive quantity within available stock is allowed.
        if (quantity <= 0 || quantity > Stock)
        {
            return false;
        }

        Stock = Stock - quantity;
        return true;
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Product ID: {ProductId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Price: {StoreConfiguration.Currency} {Price:F2}");
        Console.WriteLine($"Available stock: {Stock}");
    }

    
    public virtual decimal CalculateFinalPrice()
    {
        return Price;
    }
}

