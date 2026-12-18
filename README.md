# Sales Commission Calculator

Simple C# console app that calculates a sales employee's monthly compensation using employee data stored in variables inside the program.

## What it does

First it checks the values stored in the variables (no negative values for salary, sales, or returns, returns cannot be more than gross sales, and monthly target must be greater than zero).

If the values are valid, it calculates:
- Net sales and target achievement percentage
- Commission rate (8% for >= 150%, 5% for >= 100%, 2% for >= 50%, 0% below 50%)
- A 50% deduction on the commission if the return rate is over 10%
- A 2,000 EGP bonus if target achievement is >= 150% and return rate is <= 5%
- Final total compensation and performance status

## How to run

From the root folder of the repo, run:

```bash
dotnet run --project SalesCommission
```