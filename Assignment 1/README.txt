ASSIGNMENT 1 - SHOPPING BILL CALCULATOR

Requirements: Visual Studio with .NET 9 support and the .NET 9 SDK.

RUN IN VISUAL STUDIO
1. Open Assignment1.sln.
2. Open Program.cs to read the code.
3. Press Ctrl + F5 to run.
4. Enter customer name, product name, price per unit, and quantity.

RUN IN A TERMINAL
Open this folder and run: dotnet run

DISCOUNT RULES
Subtotal >= Rs. 10,000: 15%
Subtotal >= Rs. 5,000 and < Rs. 10,000: 10%
Subtotal < Rs. 5,000: 0%

EXAMPLE
Customer: Ali
Product: Keyboard
Price per unit: 3500
Quantity: 2
Subtotal: Rs. 7000.00
Discount: 10% = Rs. 700.00
Final amount: Rs. 6300.00

VALIDATION
Price must be numeric and greater than zero.
Quantity must be a positive whole number.
Invalid input displays an error and does not generate a receipt.

Program.cs contains comments for Parts A through E.
Output.txt contains the verified example input and actual program output.
Verification.txt lists the 14 successful checks.

CAPTURE THE REQUIRED OUTPUT SCREENSHOT
1. Run in Visual Studio using Ctrl + F5.
2. Enter Ali, Keyboard, 3500, and 2 at the prompts.
3. Keep the receipt window open (do not press a key yet).
4. Press Alt + Print Screen to capture the active output window.
5. Paste into Paint and save as Output.png in this folder.
6. Submit the screenshot alongside the solution ZIP.
