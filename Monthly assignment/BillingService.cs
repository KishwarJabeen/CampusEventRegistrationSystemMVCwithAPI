using System.Globalization;
using System.Text;

namespace SupermarketManagement;

public sealed class BillingService
{
    public Transaction CreateTransaction(Customer customer, IReadOnlyCollection<CartItem> cartItems)
    {
        if (cartItems.Count == 0)
            throw new InvalidOperationException("The cart is empty.");

        var items = cartItems.Select(item => new TransactionItem
        {
            ProductId = item.Product.Id,
            ProductName = item.Product.Name,
            UnitPrice = item.Product.Price,
            Quantity = item.Quantity,
            Total = item.Total
        }).ToList();

        var subtotal = items.Sum(item => item.Total);
        var rate = subtotal switch
        {
            > 10_000m => 0.10m,
            > 5_000m => 0.05m,
            _ => 0m
        };
        var discount = decimal.Round(subtotal * rate, 2, MidpointRounding.AwayFromZero);

        return new Transaction
        {
            Id = Guid.NewGuid(),
            PurchasedAtUtc = DateTime.UtcNow,
            CustomerId = customer.Id,
            CustomerName = customer.Name,
            CustomerPhone = customer.Phone,
            Items = items,
            Subtotal = subtotal,
            DiscountRate = rate,
            Discount = discount,
            FinalAmount = subtotal - discount
        };
    }

    public static string Money(decimal amount) => "Rs. " + amount.ToString("N2", CultureInfo.InvariantCulture);
}

public abstract class ReceiptFormatter
{
    public abstract string Format(Transaction sale);
}

public sealed class TextReceiptFormatter : ReceiptFormatter
{
    public override string Format(Transaction sale)
    {
        var receipt = new StringBuilder();
        receipt.AppendLine("SUPERMARKET RECEIPT");
        receipt.AppendLine($"Transaction: {sale.Id}");
        receipt.AppendLine($"Date: {sale.PurchasedAtUtc.ToLocalTime():yyyy-MM-dd HH:mm:ss}");
        receipt.AppendLine($"Customer: {sale.CustomerName} ({sale.CustomerPhone})");
        receipt.AppendLine();
        foreach (var item in sale.Items)
            receipt.AppendLine($"{item.ProductName} [{item.ProductId}] x{item.Quantity} @ {BillingService.Money(item.UnitPrice)} = {BillingService.Money(item.Total)}");

        receipt.AppendLine();
        receipt.AppendLine($"Subtotal: {BillingService.Money(sale.Subtotal)}");
        receipt.AppendLine($"Discount ({sale.DiscountRate * 100:0}%): {BillingService.Money(sale.Discount)}");
        receipt.AppendLine($"Final amount: {BillingService.Money(sale.FinalAmount)}");
        return receipt.ToString();
    }
}
