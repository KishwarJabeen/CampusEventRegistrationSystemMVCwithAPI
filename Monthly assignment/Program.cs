using System.Globalization;
using System.Xml;
using SupermarketManagement;

var receiptFormatter = new TextReceiptFormatter();
var files = new FileManager(Path.GetFullPath("Data"), receiptFormatter);

try
{
    using var session = files.OpenSession();
    files.RecoverCheckout();
    new SupermarketConsole(new Store(files), files, new BillingService(), receiptFormatter).Run();
    return 0;
}
catch (EndOfStreamException)
{
    return 0;
}
catch (CheckoutPendingException ex)
{
    Console.Error.WriteLine(ex.Message);
    Console.Error.WriteLine(ex.InnerException?.Message);
    return 1;
}
catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or InvalidOperationException)
{
    Console.Error.WriteLine($"Could not open or recover the store data. {ex.Message}");
    return 1;
}

internal sealed class SupermarketConsole(Store store, FileManager files, BillingService billing, ReceiptFormatter receiptFormatter)
{
    public void Run() => Menu("SUPERMARKET MANAGEMENT", ("Product management", ProductMenu),
        ("New customer purchase", StartPurchase), ("Sales reports", ReportsMenu), ("Previous transactions", ShowTransactions));

    private void ProductMenu() => Menu("PRODUCT MANAGEMENT", ("Add a product", AddProduct),
        ("Display all products", () => ShowProducts(store.Products)), ("Search by ID or name", SearchProducts),
        ("Update price and stock", UpdateProduct), ("Display low-stock products", () => ShowProducts(store.LowStockProducts())));

    private void ReportsMenu() => Menu("SALES REPORTS", ("Products ordered by price", () => ShowProducts(store.ProductsByPrice())),
        ("Products with stock below 5", () => ShowProducts(store.LowStockProducts())),
        ("Most expensive product", () => ShowProducts(store.MostExpensiveProduct() is { } product ? [product] : [])),
        ("Total products and units available", ShowInventoryTotals), ("Total sales", () => Console.WriteLine($"Total sales: {BillingService.Money(store.TotalSales())}")),
        ("Top 3 best-selling products", ShowBestSellers), ("Find transactions by customer name", ShowCustomerTransactions));

    private void AddProduct()
    {
        var id = ReadText("Product ID");
        if (store.FindProduct(id) is not null)
        {
            Console.WriteLine("That product ID is already in use.");
            return;
        }

        var name = ReadText("Product name");
        var price = ReadPrice();
        var quantity = ReadQuantity("Available stock", 0);
        store.AddProduct(new Product(id, name, price, quantity));
        Console.WriteLine("Product added.");
    }

    private void SearchProducts() => ShowProducts(store.SearchProducts(ReadText("Product ID or name")));

    private void UpdateProduct()
    {
        if (ReadProduct() is not { } product)
            return;

        ShowProducts([product]);
        store.UpdateProduct(product, ReadPrice(), ReadQuantity("New available stock", 0));
        Console.WriteLine("Product updated.");
    }

    private void StartPurchase()
    {
        var cart = new ShoppingCart(store.GetCustomer(ReadText("Customer name"), ReadText("Customer phone")));
        var checkedOut = false;
        Menu($"SHOPPING CART FOR {cart.Customer.Name}", () => !checkedOut,
            ("Display all products", () => ShowProducts(store.Products)), ("Add a product to cart", () => AddToCart(cart)),
            ("Remove a product from cart", () => RemoveFromCart(cart)), ("View cart", () => ShowCart(cart)),
            ("Checkout", () =>
            {
                var transaction = store.Checkout(cart, billing);
                checkedOut = true;
                Console.WriteLine(receiptFormatter.Format(transaction));
                Console.WriteLine($"Receipt saved to {files.ReceiptPath(transaction.Id)}");
            }));
    }

    private void AddToCart(ShoppingCart cart)
    {
        if (ReadProduct() is not { } product)
            return;

        cart.Add(product, ReadQuantity("Quantity to purchase", 1));
        Console.WriteLine("Product added to cart.");
    }

    private static void RemoveFromCart(ShoppingCart cart)
    {
        var removed = cart.Remove(ReadText("Product ID to remove"));
        Console.WriteLine(removed ? "Product removed from cart." : "Product was not found in the cart.");
    }

    private static void ShowCart(ShoppingCart cart)
    {
        if (cart.Items.Count == 0)
        {
            Console.WriteLine("The cart is empty.");
            return;
        }

        foreach (var item in cart.Items)
            Console.WriteLine($"{item.Product.Name} [{item.Product.Id}] x{item.Quantity} @ {BillingService.Money(item.Product.Price)} = {BillingService.Money(item.Total)}");

        Console.WriteLine($"Cart subtotal: {BillingService.Money(cart.Items.Sum(item => item.Total))}");
    }

    private void ShowInventoryTotals()
    {
        Console.WriteLine($"Total catalog products: {store.Products.Count()}");
        Console.WriteLine($"Products in stock: {store.Products.Count(product => product.Quantity > 0)}");
        Console.WriteLine($"Total units in stock: {store.Products.Sum(product => (long)product.Quantity)}");
    }

    private void ShowBestSellers() => ShowList(store.BestSellingProducts(), "No sales recorded.",
        product => Console.WriteLine($"{product.Name} [{product.Id}] | {product.Units} unit(s) sold"));

    private void ShowTransactions() => ShowTransactions("");

    private void ShowCustomerTransactions() => ShowTransactions(ReadText("Customer name or part of it"));

    private void ShowTransactions(string customerName) => ShowList(store.PreviousTransactions(customerName),
        "No matching transactions.", sale => Console.WriteLine(receiptFormatter.Format(sale)));

    private static void ShowProducts(IEnumerable<Product> products) => ShowList(products, "No matching products.",
        product => Console.WriteLine($"{product.Id} | {product.Name} | {BillingService.Money(product.Price)} | Stock: {product.Quantity}"));

    private static void ShowList<T>(IEnumerable<T> items, string emptyMessage, Action<T> show)
    {
        using var iterator = items.GetEnumerator();
        if (!iterator.MoveNext())
        {
            Console.WriteLine(emptyMessage);
            return;
        }

        do
        {
            show(iterator.Current);
        } while (iterator.MoveNext());
    }

    private Product? ReadProduct()
    {
        var product = store.FindProduct(ReadText("Product ID"));
        if (product is null)
            Console.WriteLine("Product ID was not found.");
        return product;
    }

    private static void Menu(string title, params (string Label, Action Run)[] options) => Menu(title, () => true, options);

    private static void Menu(string title, Func<bool> keepOpen, params (string Label, Action Run)[] options)
    {
        while (keepOpen())
        {
            Console.WriteLine($"\n{title}");
            for (var i = 0; i < options.Length; i++)
                Console.WriteLine($"{i + 1}. {options[i].Label}");
            Console.WriteLine("0. Exit / Back");

            var choice = ReadQuantity("Choose an option", 0);
            if (choice == 0)
                return;
            if (choice > options.Length)
            {
                Console.WriteLine("Choose a number from the menu.");
                continue;
            }

            try
            {
                options[choice - 1].Run();
            }
            catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException or UnauthorizedAccessException
                || ex is IOException and not EndOfStreamException)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("The calculated amount is too large.");
            }
        }
    }

    private static string ReadText(string label)
    {
        while (true)
        {
            var input = ReadLine(label);
            if (input.Length > 0)
            {
                try
                {
                    return XmlConvert.VerifyXmlChars(input);
                }
                catch (XmlException)
                {
                    Console.WriteLine("Remove invalid characters and try again.");
                    continue;
                }
            }
            Console.WriteLine("Enter a value.");
        }
    }

    private static decimal ReadPrice()
    {
        while (true)
        {
            var input = ReadLine("Unit price in rupees (e.g. 1500.50)");
            if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var price)
                && price > 0 && decimal.Round(price, 2) == price)
                return price;
            Console.WriteLine("Enter a positive price with up to two decimal places.");
        }
    }

    private static int ReadQuantity(string label, int minimum)
    {
        while (true)
        {
            if (int.TryParse(ReadLine(label), out var quantity) && quantity >= minimum)
                return quantity;
            Console.WriteLine($"Enter a whole number of at least {minimum}.");
        }
    }

    private static string ReadLine(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }
}
