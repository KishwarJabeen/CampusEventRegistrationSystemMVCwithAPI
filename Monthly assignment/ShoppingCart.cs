namespace SupermarketManagement;

public sealed class ShoppingCart
{
    private readonly Dictionary<string, CartItem> _items = new(StringComparer.OrdinalIgnoreCase);

    public ShoppingCart(Customer customer) => Customer = customer;

    public Customer Customer { get; }
    public IReadOnlyCollection<CartItem> Items => _items.Values;

    public void Add(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var existingQuantity = _items.GetValueOrDefault(product.Id)?.Quantity ?? 0;
        if (quantity > product.Quantity - existingQuantity)
            throw new InvalidOperationException($"Only {product.Quantity} unit(s) in stock. Your cart already contains {existingQuantity}.");

        _items[product.Id] = new CartItem(product, existingQuantity + quantity);
    }

    public bool Remove(string productId) => _items.Remove(productId.Trim());
}
