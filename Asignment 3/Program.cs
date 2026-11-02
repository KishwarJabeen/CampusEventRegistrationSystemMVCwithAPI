using SupermarketBilling;

Console.WriteLine($"{StoreConfiguration.StoreName} - SUPERMARKET BILLING SYSTEM");
Console.WriteLine($"Address: {StoreConfiguration.StoreAddress}");
Console.WriteLine("Task 1 - Payment Interface");
Console.WriteLine("Demo only: each example shows a separate simulated payment.");
Console.WriteLine();

// Step 3: Use a sample amount until billing is integrated in Task 4.
decimal amount = 2500m;

// Step 4: The same interface can refer to different payment classes.
IPayment cashPayment = new CashPayment();
cashPayment.ProcessPayment(amount);
Console.WriteLine();

IPayment cardPayment = new CardPayment();
cardPayment.ProcessPayment(amount);
Console.WriteLine();

IPayment jazzCashPayment = new JazzCashPayment();
jazzCashPayment.ProcessPayment(amount);
Console.WriteLine();

IPayment easyPaisaPayment = new EasyPaisaPayment();
easyPaisaPayment.ProcessPayment(amount);

Console.WriteLine();
Console.WriteLine("Task 2 - Discount Abstraction");
Console.WriteLine($"Each example applies a separate discount to {StoreConfiguration.Currency} {amount:F2}.");
Console.WriteLine();

// Step 5: A Discount reference can hold any derived discount object.
Discount[] discounts =
{
    new PercentageDiscount(10m),
    new FixedDiscount(300m),
    new NoDiscount()
};

foreach (Discount discount in discounts)
{
    // The same method call runs the selected class's override.
    decimal discountAmount = discount.CalculateDiscount(amount);
    decimal finalAmount = amount - discountAmount;

    Console.WriteLine($"Discount type: {discount.DiscountName}");
    Console.WriteLine($"Original amount: {StoreConfiguration.Currency} {amount:F2}");
    Console.WriteLine($"Discount amount: {StoreConfiguration.Currency} {discountAmount:F2}");
    Console.WriteLine($"Amount after discount: {StoreConfiguration.Currency} {finalAmount:F2}");
    Console.WriteLine();
}

// Task 3: Access static members directly, without creating an object.
Console.WriteLine("Task 3 - Static Store Configuration");
Console.WriteLine($"Store name: {StoreConfiguration.StoreName}");
Console.WriteLine($"Store address: {StoreConfiguration.StoreAddress}");
Console.WriteLine($"Tax percentage: {StoreConfiguration.TaxPercentage}%");
Console.WriteLine($"Currency: {StoreConfiguration.Currency}");
Console.WriteLine();

decimal tax = StoreConfiguration.CalculateTax(amount);
decimal amountWithTax = amount + tax;

Console.WriteLine($"Sample amount before tax: {StoreConfiguration.Currency} {amount:F2}");
Console.WriteLine($"Tax amount: {StoreConfiguration.Currency} {tax:F2}");
Console.WriteLine($"Amount including tax: {StoreConfiguration.Currency} {amountWithTax:F2}");
