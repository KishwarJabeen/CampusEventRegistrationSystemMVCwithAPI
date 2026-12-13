namespace SupermarketManagement;

public sealed class Store
{
    public const int LowStockThreshold = 5;
    private readonly FileManager _files;
    private List<Product> _products;
    private List<Customer> _customers;
    private List<Transaction> _transactions;

    public Store(FileManager files)
    {
        _files = files;
        _products = files.LoadProducts();
        _customers = files.LoadCustomers();
        _transactions = files.LoadTransactions();
    }

    public IEnumerable<Product> Products => _products.AsReadOnly();

    public Product? FindProduct(string id) => _products.FirstOrDefault(product =>
        product.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Product> SearchProducts(string query) => _products.Where(product =>
        product.Id.Equals(query, StringComparison.OrdinalIgnoreCase)
        || product.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Product> LowStockProducts() => _products.Where(product => product.Quantity < LowStockThreshold);

    public void AddProduct(Product product)
    {
        if (FindProduct(product.Id) is not null)
            throw new InvalidOperationException("That product ID is already in use.");

        SaveProducts([.. _products, product]);
    }

    public void UpdateProduct(Product product, decimal price, int quantity)
    {
        var updated = new Product(product.Id, product.Name, price, quantity);
        SaveProducts(_products.Select(current => current.Id == product.Id ? updated : current).ToList());
    }

    public Customer GetCustomer(string name, string phone) => _customers.FirstOrDefault(customer =>
        customer.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && customer.Phone == phone)
        ?? new Customer(Guid.NewGuid(), name, phone);

    public Transaction Checkout(ShoppingCart cart, BillingService billing)
    {
        var currentItems = cart.Items.Select(item =>
        {
            var product = FindProduct(item.Product.Id);
            if (product is null || product.Quantity < item.Quantity)
                throw new InvalidOperationException($"Insufficient stock for {item.Product.Name}.");

            return new CartItem(product, item.Quantity);
        }).ToList();

        var sale = billing.CreateTransaction(cart.Customer, currentItems);
        var purchased = sale.Items.ToDictionary(item => item.ProductId, item => item.Quantity, StringComparer.OrdinalIgnoreCase);
        var products = _products.Select(product => purchased.TryGetValue(product.Id, out var quantity)
            ? new Product(product.Id, product.Name, product.Price, product.Quantity - quantity)
            : product).ToList();
        var customers = _customers.Any(customer => customer.Id == cart.Customer.Id)
            ? _customers
            : [.. _customers, cart.Customer];
        List<Transaction> transactions = [.. _transactions, sale];

        _files.SaveCheckout(products, customers, transactions);
        _products = products;
        _customers = customers;
        _transactions = transactions;
        return sale;
    }

    public IEnumerable<Product> ProductsByPrice() => _products.OrderBy(product => product.Price).ThenBy(product => product.Name);

    public Product? MostExpensiveProduct() => _products.OrderByDescending(product => product.Price).FirstOrDefault();

    public decimal TotalSales() => _transactions.Sum(sale => sale.FinalAmount);

    public IEnumerable<(string Name, string Id, long Units)> BestSellingProducts() => _transactions
        .SelectMany(sale => sale.Items)
        .GroupBy(item => item.ProductId, StringComparer.OrdinalIgnoreCase)
        .Select(group => (Name: group.First().ProductName, Id: group.Key, Units: group.Sum(item => (long)item.Quantity)))
        .OrderByDescending(product => product.Units)
        .ThenBy(product => product.Id, StringComparer.OrdinalIgnoreCase)
        .Take(3);

    public IEnumerable<Transaction> PreviousTransactions(string customerName) => _files.LoadTransactions()
        .Where(sale => sale.CustomerName.Contains(customerName, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(sale => sale.PurchasedAtUtc);

    private void SaveProducts(List<Product> products)
    {
        _files.SaveProducts(products);
        _products = products;
    }
}
