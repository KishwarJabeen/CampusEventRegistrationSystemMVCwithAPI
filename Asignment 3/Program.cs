using SupermarketBilling;

Console.WriteLine($"{StoreConfiguration.StoreName} - SUPERMARKET BILLING SYSTEM");
Console.WriteLine($"Address: {StoreConfiguration.StoreAddress}");
Console.WriteLine("Tasks 4 and 5 - Billing, Payment and Final Receipt");
Console.WriteLine("Assignment demo: payments are simulated.");

// Step 1: Reuse the Product class from Assignment 2.
Product[] products =
{
    new Product(1, "Rice (1 kg)", 350m, 20),
    new Product(2, "Headphones", 2500m, 10),
    new Product(3, "T-Shirt", 1200m, 15)
};

decimal subtotal = 0m;
// Save each purchased line so it can be printed after payment.
List<string> receiptLines = new List<string>();

// Step 2: Allow several products, including repeated selections.
while (true)
{
    Console.WriteLine();
    Console.WriteLine("Available products:");
    Console.WriteLine($"All prices are in {StoreConfiguration.Currency}");
    Console.WriteLine($"{"ID",-4}{"Product",-20}{"Price",10}{"Stock",8}");

    foreach (Product product in products)
    {
        Console.WriteLine($"{product.ProductId,-4}{product.Name,-20}{product.Price,10:F2}{product.Stock,8}");
    }

    int? productId = ReadNumber("Select product ID (0 to finish shopping): ", 0, products.Length);
    if (productId == null)
    {
        return;
    }

    if (productId == 0)
    {
        break;
    }

    // Product IDs in this sample are 1, 2 and 3; array indexes start at 0.
    Product selectedProduct = products[productId.Value - 1];
    if (selectedProduct.Stock == 0)
    {
        Console.WriteLine("This product is out of stock. Select another product.");
        continue;
    }

    int? quantity = ReadNumber("Enter quantity (0 to cancel this selection): ", 0, selectedProduct.Stock);
    if (quantity == null)
    {
        return;
    }

    if (quantity == 0)
    {
        continue;
    }

    if (!selectedProduct.ReduceStock(quantity.Value))
    {
        Console.WriteLine("Not enough stock. Please select again.");
        continue;
    }

    decimal lineTotal = selectedProduct.Price * quantity.Value;
    subtotal += lineTotal;
    receiptLines.Add($"{selectedProduct.ProductId,-4}{selectedProduct.Name,-20}{quantity.Value,5}{selectedProduct.Price,12:F2}{lineTotal,12:F2}");
    Console.WriteLine($"Added {quantity.Value} x {selectedProduct.Name}: {StoreConfiguration.Currency} {lineTotal:F2}");
}

if (subtotal == 0m)
{
    Console.WriteLine("No products purchased. No payment required.");
    return;
}

// Step 3: Select one discount policy for the whole bill.
Console.WriteLine();
Console.WriteLine($"Subtotal: {StoreConfiguration.Currency} {subtotal:F2}");
Console.WriteLine("Select discount type:");
Console.WriteLine("1. Percentage Discount (10%)");
Console.WriteLine($"2. Fixed Discount ({StoreConfiguration.Currency} 300.00)");
Console.WriteLine("3. No Discount");

int? discountChoice = ReadNumber("Enter discount choice: ", 1, 3);
if (discountChoice == null)
{
    return;
}

Discount discount = discountChoice.Value switch
{
    1 => new PercentageDiscount(10m),
    2 => new FixedDiscount(300m),
    _ => new NoDiscount()
};

string discountDescription = discountChoice.Value switch
{
    1 => $"{discount.DiscountName} (10%)",
    2 => $"{discount.DiscountName} ({StoreConfiguration.Currency} 300.00)",
    _ => discount.DiscountName
};

// Step 4: Apply discount first, then calculate tax on the discounted amount.
decimal discountAmount = discount.CalculateDiscount(subtotal);
decimal discountedAmount = subtotal - discountAmount;
decimal taxAmount = StoreConfiguration.CalculateTax(discountedAmount);
decimal finalAmount = discountedAmount + taxAmount;

Console.WriteLine();
Console.WriteLine("BILL SUMMARY");
Console.WriteLine($"Subtotal: {StoreConfiguration.Currency} {subtotal:F2}");
Console.WriteLine($"Applied discount: {discountDescription}");
Console.WriteLine($"Discount amount: {StoreConfiguration.Currency} {discountAmount:F2}");
Console.WriteLine($"Amount after discount: {StoreConfiguration.Currency} {discountedAmount:F2}");
Console.WriteLine($"Tax ({StoreConfiguration.TaxPercentage}%): {StoreConfiguration.Currency} {taxAmount:F2}");
Console.WriteLine($"Final payable amount: {StoreConfiguration.Currency} {finalAmount:F2}");

// A fixed discount may cover the entire bill.
if (finalAmount == 0m)
{
    Console.WriteLine("The discount covers the full bill. No payment required.");
    PrintReceipt("Not required", "Settled - no payment required");
    return;
}

// Step 5: Select one payment implementation through the IPayment interface.
Console.WriteLine();
Console.WriteLine("Select payment method:");
Console.WriteLine("1. Cash");
Console.WriteLine("2. Card");
Console.WriteLine("3. JazzCash");
Console.WriteLine("4. EasyPaisa");

int? paymentChoice = ReadNumber("Enter payment choice: ", 1, 4);
if (paymentChoice == null)
{
    return;
}

IPayment payment = paymentChoice.Value switch
{
    1 => new CashPayment(),
    2 => new CardPayment(),
    3 => new JazzCashPayment(),
    _ => new EasyPaisaPayment()
};

Console.WriteLine();
payment.ProcessPayment(finalAmount);

string paymentMethod = paymentChoice.Value switch
{
    1 => "Cash",
    2 => "Card",
    3 => "JazzCash",
    _ => "EasyPaisa"
};

// Task 5: Print only after the simulated payment completes successfully.
PrintReceipt(paymentMethod, "Successful (simulated)");

// This local function reads the purchased lines and totals from this transaction.
void PrintReceipt(string paymentMethod, string paymentStatus)
{
    Console.WriteLine();
    Console.WriteLine("=====================================================");
    Console.WriteLine("                    FINAL RECEIPT");
    Console.WriteLine(StoreConfiguration.StoreName);
    Console.WriteLine(StoreConfiguration.StoreAddress);
    Console.WriteLine("=====================================================");
    Console.WriteLine($"All prices and amounts are in {StoreConfiguration.Currency}");
    Console.WriteLine($"{"ID",-4}{"Product",-20}{"Qty",5}{"Unit Price",12}{"Total",12}");

    foreach (string line in receiptLines)
    {
        Console.WriteLine(line);
    }

    Console.WriteLine("-----------------------------------------------------");
    Console.WriteLine($"Subtotal: {StoreConfiguration.Currency} {subtotal:F2}");
    Console.WriteLine($"Applied discount: {discountDescription}");
    Console.WriteLine($"Discount amount: {StoreConfiguration.Currency} {discountAmount:F2}");
    Console.WriteLine($"Amount after discount: {StoreConfiguration.Currency} {discountedAmount:F2}");
    Console.WriteLine($"Tax ({StoreConfiguration.TaxPercentage}%): {StoreConfiguration.Currency} {taxAmount:F2}");
    Console.WriteLine($"Final payable amount: {StoreConfiguration.Currency} {finalAmount:F2}");
    Console.WriteLine($"Selected payment method: {paymentMethod}");
    Console.WriteLine($"Payment status: {paymentStatus}");
    Console.WriteLine("=====================================================");
    Console.WriteLine($"Thank you for shopping at {StoreConfiguration.StoreName}!");
}

// Shared input validation: keep asking until an allowed whole number is entered.
// null means input ended, so the caller stops without processing payment.
static int? ReadNumber(string prompt, int minimum, int maximum)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Input ended. Transaction stopped.");
            return null;
        }

        if (int.TryParse(input, out int number) && number >= minimum && number <= maximum)
        {
            return number;
        }

        Console.WriteLine($"Please enter a whole number between {minimum} and {maximum}.");
    }
}
