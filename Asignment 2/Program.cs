
using SupermarketBilling;
using System.Xml.Linq;

Console.WriteLine("Supermarket Billing System");
Console.WriteLine();


//Task 1 — Create the base class
//Create a Product class with :
//Product ID and name
//Price and available stock
//A method to display product details
//A method to calculate the final price

Console.WriteLine("Task 1 - Product Class");
Console.WriteLine();

Product product = new Product(1, "Rice (1 kg)", 350m, 20);

product.DisplayDetails();
Console.WriteLine($"Final price per unit: Rs. {product.CalculateFinalPrice():F2}");
Console.WriteLine();

// Task 2: Create objects of the classes that inherit from Product.
//GroceryProduct
//ElectronicProduct
//ClothingProduct
//Each class should inherit common properties and behavior from Product.


Console.WriteLine("Task 2 - Inheritance");
Console.WriteLine();

GroceryProduct grocery = new GroceryProduct(1, "Rice (1 kg)", 350m, 20);
ElectronicProduct electronic = new ElectronicProduct(2, "Headphones", 2500m, 10);
ClothingProduct clothing = new ClothingProduct(3, "T-Shirt", 1200m, 15);

Console.WriteLine("Category: Grocery");
grocery.DisplayDetails();
Console.WriteLine($"Final price per unit: Rs. {grocery.CalculateFinalPrice():F2}");
Console.WriteLine();

Console.WriteLine("Category: Electronics");
electronic.DisplayDetails();
Console.WriteLine($"Final price per unit: Rs. {electronic.CalculateFinalPrice():F2}");
Console.WriteLine();

Console.WriteLine("Category: Clothing");
clothing.DisplayDetails();
Console.WriteLine($"Final price per unit: Rs. {clothing.CalculateFinalPrice():F2}");


//Task 3 — Apply encapsulation and properties
//Prevent invalid negative prices and stock quantities.
//Use properties to control access to product information.
//Make sure a product's stock cannot be reduced below zero.

Console.WriteLine();
Console.WriteLine("Task 3 - Encapsulation and Properties");
Console.WriteLine();

try
{
    grocery.Price = -100m;
}
catch (ArgumentOutOfRangeException exception)
{
    Console.WriteLine(exception.Message);
}
Console.WriteLine($"Price after rejected change: Rs. {grocery.Price:F2}");
Console.WriteLine();

try
{
    grocery.Stock = -5;
}
catch (ArgumentOutOfRangeException exception)
{
    Console.WriteLine(exception.Message);
}
Console.WriteLine($"Stock after rejected change: {grocery.Stock}");
Console.WriteLine();

Console.WriteLine($"Reduce stock by 3: {grocery.ReduceStock(3)}");
Console.WriteLine($"Remaining stock: {grocery.Stock}");
Console.WriteLine($"Reduce stock by 100: {grocery.ReduceStock(100)}");
Console.WriteLine($"Reduce stock by 0: {grocery.ReduceStock(0)}");
Console.WriteLine($"Reduce stock by -1: {grocery.ReduceStock(-1)}");
Console.WriteLine($"Stock after rejected quantities: {grocery.Stock}");

Console.WriteLine($"Reduce all remaining stock: {grocery.ReduceStock(17)}");
Console.WriteLine($"Remaining stock: {grocery.Stock}");
Console.WriteLine($"Reduce stock by 1 when empty: {grocery.ReduceStock(1)}");
Console.WriteLine($"Final stock: {grocery.Stock}");

// Fresh products keep Task 3's stock demonstration separate from purchases.
Product[] products =
{
    new GroceryProduct(1, "Rice (1 kg)", 350m, 20),
    new ElectronicProduct(2, "Headphones", 2500m, 10),
    new ClothingProduct(3, "T-Shirt", 1200m, 15)
};

//Task 4 — Demonstrate polymorphism
// The same method call uses each product type's override.
//Override the price-calculation method so each product type has its own pricing rule. For example, electronics may have a discount, while groceries may have a different discount or no discount.
//Console.WriteLine();
//Console.WriteLine("Task 4 - Polymorphism");
//Console.WriteLine("Discounts: Grocery 0%, Electronics 10%, Clothing 5%");

foreach (Product item in products)
{
    Console.WriteLine($"{item.Name}: Original Rs. {item.Price:F2}, Final Rs. {item.CalculateFinalPrice():F2}");
}

//Task 5 — Generate a bill
//Allow the customer to purchase multiple products.
//Ask for the quantity of each product.
//Validate that sufficient stock is available.
//Calculate the subtotal and final amount.
//Display an itemized bill.

Console.WriteLine();
Console.WriteLine("Task 5 - Generate a Bill");
Console.WriteLine("Enter a quantity for each product. Enter 0 to skip a product.");

List<string> billLines = new List<string>();
decimal subtotal = 0m;
decimal finalAmount = 0m;

foreach (Product item in products)
{
    Console.WriteLine();
    item.DisplayDetails();
    decimal finalUnitPrice = item.CalculateFinalPrice();
    Console.WriteLine($"Price per unit after discount: Rs. {finalUnitPrice:F2}");

    while (true)
    {
        Console.Write("Quantity (0 to skip): ");
        string? input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Input ended. Billing stopped.");
            return;
        }

        if (!int.TryParse(input, out int quantity) || quantity < 0)
        {
            Console.WriteLine("Please enter a whole number of 0 or more.");
            continue;
        }

        if (quantity == 0)
        {
            break;
        }

        if (!item.ReduceStock(quantity))
        {
            Console.WriteLine($"Not enough stock. Only {item.Stock} available. Try again.");
            continue;
        }

        decimal lineSubtotal = item.Price * quantity;
        decimal lineTotal = finalUnitPrice * quantity;

        subtotal += lineSubtotal;
        finalAmount += lineTotal;

        billLines.Add($"{item.ProductId,-4}{item.Name,-18}{quantity,5}{item.Price,12:F2}{finalUnitPrice,12:F2}{lineTotal,12:F2}");
        Console.WriteLine($"Added {quantity} x {item.Name}. Remaining stock: {item.Stock}");
        break;
    }
}

Console.WriteLine();
Console.WriteLine("========================= CUSTOMER BILL =======================");
Console.WriteLine("All amounts are in Rs. Net/unit includes the category discount.");
Console.WriteLine($"{"ID",-4}{"Product",-18}{"Qty",5}{"Price/unit",12}{"Net/unit",12}{"Total",12}");

foreach (string line in billLines)
{
    Console.WriteLine(line);
}

if (billLines.Count == 0)
{
    Console.WriteLine("No products purchased.");
}

Console.WriteLine("---------------------------------------------------------------");
Console.WriteLine($"Subtotal before discounts: Rs. {subtotal:F2}");
Console.WriteLine($"Total discount:            Rs. {subtotal - finalAmount:F2}");
Console.WriteLine($"Final amount:              Rs. {finalAmount:F2}");
Console.WriteLine("===============================================================");


//Task 6 — Demonstrate the application
//Create objects for at least one product from each category and demonstrate that the application behaves differently for each type.


Console.WriteLine();
Console.WriteLine("Task 6 - Demonstrate Different Product Types");
Console.WriteLine("Each demo product starts at Rs. 1000.00.");
Console.WriteLine("These examples are separate from the customer's bill.");

GroceryProduct demoGrocery = new GroceryProduct(101, "Flour Bag", 1000m, 5);
ElectronicProduct demoElectronic = new ElectronicProduct(102, "Computer Mouse", 1000m, 5);
ClothingProduct demoClothing = new ClothingProduct(103, "Shirt", 1000m, 5);

Product[] demoProducts = { demoGrocery, demoElectronic, demoClothing };

foreach (Product demoItem in demoProducts)
{
    decimal demoFinalPrice = demoItem.CalculateFinalPrice();

    Console.WriteLine();
    Console.WriteLine($"Product type: {demoItem.GetType().Name}");
    demoItem.DisplayDetails();
    Console.WriteLine($"Discount per unit: Rs. {demoItem.Price - demoFinalPrice:F2}");
    Console.WriteLine($"Final price per unit: Rs. {demoFinalPrice:F2}");
}

