Console.WriteLine("SHOPPING BILL CALCULATOR");
Console.WriteLine();

// Part A: Collect customer and product information.
Console.Write("Enter customer name: ");
string customerName = Console.ReadLine() ?? "";

Console.Write("Enter product name: ");
string productName = Console.ReadLine() ?? "";

if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(productName))
{
    Console.WriteLine("Error: Customer name and product name cannot be empty.");
    return;
}

Console.Write("Enter price per unit: ");
if (!decimal.TryParse(Console.ReadLine(), out decimal pricePerUnit) || pricePerUnit <= 0)
{
    Console.WriteLine("Error: Price per unit must be a valid number greater than zero.");
    return;
}

Console.Write("Enter quantity: ");
if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
{
    Console.WriteLine("Error: Quantity must be a whole number greater than zero.");
    return;
}

// Part B: Calculate the subtotal.
decimal subtotal;
try
{
    subtotal = pricePerUnit * quantity;
}
catch (OverflowException)
{
    Console.WriteLine("Error: The purchase amount is too large. Use a smaller price or quantity.");
    return;
}

// Part C: Choose the discount using if, else if, and else.
int discountPercentage;

if (subtotal >= 10000m)
{
    discountPercentage = 15;
}
else if (subtotal >= 5000m)
{
    discountPercentage = 10;
}
else
{
    discountPercentage = 0;
}

decimal discountAmount = decimal.Round(
    subtotal * (discountPercentage / 100m), 2, MidpointRounding.AwayFromZero);

// Part D: Calculate the final payable amount.
decimal finalAmount = subtotal - discountAmount;

// Part E: Display a receipt. F2 shows two digits after the decimal point.
Console.WriteLine();
Console.WriteLine("==================================================");
Console.WriteLine("                 ABC RETAIL STORE");
Console.WriteLine("                 SHOPPING RECEIPT");
Console.WriteLine("==================================================");
Console.WriteLine($"Customer name       : {customerName.Trim()}");
Console.WriteLine($"Product name        : {productName.Trim()}");
Console.WriteLine($"Price per unit      : Rs. {pricePerUnit:F2}");
Console.WriteLine($"Quantity purchased  : {quantity}");
Console.WriteLine("--------------------------------------------------");
Console.WriteLine($"Subtotal            : Rs. {subtotal:F2}");
Console.WriteLine($"Discount percentage : {discountPercentage}%");
Console.WriteLine($"Discount amount     : Rs. {discountAmount:F2}");
Console.WriteLine("--------------------------------------------------");
Console.WriteLine($"Final amount payable: Rs. {finalAmount:F2}");
Console.WriteLine("==================================================");
Console.WriteLine("              Thank you for shopping!");

// Keep the output visible when running the application directly.
if (!Console.IsInputRedirected)
{
    Console.WriteLine();
    Console.WriteLine("Press any key to close...");
    Console.ReadKey(true);
}
