# SimpleCalculator

A small Windows Forms calculator written in C# and targeting .NET 8.

## Run on Windows

Install the .NET 8 SDK (or Visual Studio with the .NET desktop development workload) and open the solution. From the project folder:

```powershell
dotnet run --project SimpleCalculatorGUI.csproj
```

Use the keypad or keyboard. Both the comma and period keys enter a decimal point. Enter calculates; Escape clears; Backspace removes the previous character. After a result, entering a number starts a new expression; an operator continues the calculation.

The calculator supports decimal numbers, addition, subtraction, multiplication and division with standard precedence. Invalid expressions, division by zero and overflow show an error. The next number starts a fresh calculation.

## Tests

The arithmetic engine has no Windows dependency. Run the 15 console checks using the .NET 8 SDK on Windows, Linux or macOS:

```sh
dotnet run --project tests/CalculatorChecks.csproj
```

For the Windows UI, try resizing the window, navigating the keypad with Tab, entering 1 / 2 = followed by * 4 =, and recovering from division by zero.
