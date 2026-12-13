using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace SupermarketManagement;

public sealed class FileManager
{
    private const string ProductsFile = "Products.json";
    private const string CustomersFile = "Customers.json";
    private const string TransactionsXml = "Transactions.xml";
    private const string TransactionsJson = "Transactions.json";
    private const string PendingFile = "PendingCheckout.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly XmlSerializer TransactionSerializer = new(typeof(List<Transaction>));
    private readonly string _directory;
    private readonly ReceiptFormatter _receiptFormatter;

    public FileManager(string directory, ReceiptFormatter receiptFormatter)
    {
        _directory = directory;
        _receiptFormatter = receiptFormatter;
    }

    public FileStream OpenSession()
    {
        Directory.CreateDirectory(_directory);
        return new FileStream(PathFor(".store.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    public List<Product> LoadProducts()
    {
        var products = ReadJson<List<Product>>(ProductsFile, []);
        if (products.Any(product => product is null)
            || products.Select(product => product.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() != products.Count)
            throw new InvalidDataException($"{ProductsFile} contains an empty product or duplicate product IDs.");

        return products;
    }

    public List<Customer> LoadCustomers()
    {
        var customers = ReadJson<List<Customer>>(CustomersFile, []);
        if (customers.Any(customer => customer is null)
            || customers.Select(customer => customer.Id).Distinct().Count() != customers.Count)
            throw new InvalidDataException($"{CustomersFile} contains an empty customer or duplicate customer IDs.");

        return customers;
    }

    public List<Transaction> LoadTransactions()
    {
        var transactions = File.Exists(PathFor(TransactionsXml))
            ? ReadTransactionsXml()
            : ReadJson<List<Transaction>>(TransactionsJson, []);

        if (transactions.Any(sale => sale is null || sale.Id == Guid.Empty || sale.CustomerId == Guid.Empty
            || string.IsNullOrWhiteSpace(sale.CustomerName) || string.IsNullOrWhiteSpace(sale.CustomerPhone)
            || sale.PurchasedAtUtc == default || sale.Items is not { Count: > 0 }
            || sale.Items.Any(item => item is null || string.IsNullOrWhiteSpace(item.ProductId)
                || string.IsNullOrWhiteSpace(item.ProductName) || item.Quantity <= 0 || item.UnitPrice <= 0 || item.Total <= 0)
            || sale.Discount < 0 || sale.Subtotal <= 0 || sale.FinalAmount < 0)
            || transactions.Select(sale => sale.Id).Distinct().Count() != transactions.Count)
            throw new InvalidDataException("The transaction history contains incomplete or duplicate records.");

        return transactions;
    }

    public void SaveProducts(List<Product> products) => SaveJson(ProductsFile, products);

    public string ReceiptPath(Guid transactionId) => Path.Combine(_directory, "Receipts", transactionId.ToString("N"), "Receipt.txt");

    public void SaveCheckout(List<Product> products, List<Customer> customers, List<Transaction> transactions)
    {
        var checkout = new PendingCheckout(products, customers, transactions);
        SaveJson(PendingFile, checkout);
        try
        {
            FinishCheckout(checkout);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            throw new CheckoutPendingException("Checkout was recorded for recovery. Restart the app to finish saving it before making another sale.", ex);
        }
    }

    public void RecoverCheckout()
    {
        if (!File.Exists(PathFor(PendingFile)))
            return;

        var pending = ReadJson<PendingCheckout>(PendingFile, null!);
        if (pending.Products is null || pending.Customers is null || pending.Transactions is not { Count: > 0 }
            || pending.Transactions[^1] is null || pending.Transactions[^1].Id == Guid.Empty)
            throw new InvalidDataException($"{PendingFile} is incomplete.");

        FinishCheckout(pending);
    }

    private void FinishCheckout(PendingCheckout checkout)
    {
        var sale = checkout.Transactions[^1];
        var receipt = _receiptFormatter.Format(sale);
        SaveProducts(checkout.Products);
        SaveJson(CustomersFile, checkout.Customers);
        SaveJson(TransactionsJson, checkout.Transactions);
        WriteAtomically(PathFor(TransactionsXml), stream => TransactionSerializer.Serialize(stream, checkout.Transactions));
        WriteAtomically(ReceiptPath(sale.Id), stream => stream.Write(Encoding.UTF8.GetBytes(receipt)));
        File.Delete(PathFor(PendingFile));
    }

    private List<Transaction> ReadTransactionsXml()
    {
        try
        {
            using var stream = File.OpenRead(PathFor(TransactionsXml));
            using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
            return (List<Transaction>?)TransactionSerializer.Deserialize(reader)
                ?? throw new InvalidDataException($"{TransactionsXml} contains no transaction list.");
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidDataException($"{TransactionsXml} contains invalid XML data.", ex);
        }
    }

    private T ReadJson<T>(string fileName, T missingValue) where T : class
    {
        if (!File.Exists(PathFor(fileName)))
            return missingValue;

        try
        {
            using var stream = File.OpenRead(PathFor(fileName));
            return JsonSerializer.Deserialize<T>(stream, JsonOptions)
                ?? throw new InvalidDataException($"{fileName} contains no data.");
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new InvalidDataException($"{fileName} contains invalid JSON data.", ex);
        }
    }

    private void SaveJson<T>(string fileName, T value) =>
        WriteAtomically(PathFor(fileName), stream => JsonSerializer.Serialize(stream, value, JsonOptions));

    private string PathFor(string fileName) => Path.Combine(_directory, fileName);

    private static void WriteAtomically(string path, Action<FileStream> write)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                write(stream);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private sealed record PendingCheckout(List<Product> Products, List<Customer> Customers, List<Transaction> Transactions);
}

public sealed class CheckoutPendingException(string message, Exception innerException) : Exception(message, innerException);
