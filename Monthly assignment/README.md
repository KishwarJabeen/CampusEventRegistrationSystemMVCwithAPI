# Supermarket Management System

A C# console application for product management, shopping, checkout, and sales reporting. It uses .NET 9 and the standard library.

## Run the application

Open a terminal in the project folder and run `dotnet run`. You can also open `SupermarketManagement.csproj` in Visual Studio and run it there.

1. From **Product management**, add a few products with unique IDs, names, prices, and stock quantities. Search by ID or part of a name, update prices and stock, or view products with fewer than five units.
2. Select **New customer purchase**, enter the customer's name and phone number, then add products by ID. Adding the same ID again increases its cart quantity, and removing an ID removes its entire cart line. Backing out of the cart cancels the purchase.
3. Select **Checkout** to print and save the receipt, record the sale, and deduct purchased quantities from inventory.
4. Open **Sales reports** for price ordering, low stock, the most expensive product, inventory counts, net sales, the top three products by units sold, and customer-name searches. **Previous transactions** shows all saved sales.

## Discount rules

| Purchase subtotal | Discount |
| --- | --- |
| More than Rs. 10,000 | 10% |
| More than Rs. 5,000 and up to Rs. 10,000 | 5% |
| Rs. 5,000 or less | 0% |

A subtotal of Rs. 12,000 gets a Rs. 1,200 discount, leaving Rs. 10,800 payable. Discounts are rounded to two decimal places.

## Saved data

Files are created in `Data` under the app's working directory as items and purchases are saved.

| File | Contents |
| --- | --- |
| `Products.json` | Catalog, prices, and stock |
| `Customers.json` | Customers who completed a purchase |
| `Transactions.xml` | Complete purchase history, including original prices and quantities |
| `Transactions.json` | The same complete history in JSON, also used if the XML file is missing |
| `Receipts/<transaction-id>/Receipt.txt` | An individual receipt for each sale |

Missing data files start empty when no corresponding saved history exists. If a file required to load the store is invalid, the app reports the problem and keeps the file for repair. A pending checkout is recovered on the next startup if saving is interrupted.

`Product` and `ShoppingCart` encapsulate their state, `Store` manages inventory and LINQ reports, and `BillingService` calculates completed transactions. `TextReceiptFormatter` inherits from the abstract `ReceiptFormatter` and overrides `Format`. `FileManager` handles serialization and file updates.
