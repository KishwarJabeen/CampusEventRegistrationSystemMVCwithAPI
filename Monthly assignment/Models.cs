namespace SupermarketManagement;

public sealed class Product
{
    private decimal _price;
    private int _quantity;

    public Product(string id, string name, decimal price, int quantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Id = id.Trim();
        Name = name.Trim();
        Price = price;
        Quantity = quantity;
    }

    public string Id { get; }
    public string Name { get; }

    public decimal Price
    {
        get => _price;
        private set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _price = value;
        }
    }

    public int Quantity
    {
        get => _quantity;
        private set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _quantity = value;
        }
    }
}

public sealed class Customer
{
    public Customer(Guid id, string name, string phone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);
        if (id == Guid.Empty)
            throw new ArgumentException("Customer ID is required.", nameof(id));

        Id = id;
        Name = name.Trim();
        Phone = phone.Trim();
    }

    public Guid Id { get; }
    public string Name { get; }
    public string Phone { get; }
}

public sealed class CartItem
{
    public CartItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        Product = product;
        Quantity = quantity;
    }

    public Product Product { get; }
    public int Quantity { get; }
    public decimal Total => Product.Price * Quantity;
}

// Public setters allow XmlSerializer to restore completed sales, including the original prices.
public sealed class Transaction
{
    public Guid Id { get; set; }
    public DateTime PurchasedAtUtc { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public List<TransactionItem> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalAmount { get; set; }
}

public sealed class TransactionItem
{
    public string ProductId { get; set; } = "";
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}
