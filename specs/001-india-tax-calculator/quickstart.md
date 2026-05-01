# Quickstart: India Tax Calculator Desktop App

## Prerequisites

- .NET 8 SDK installed
- SQL Server Express or LocalDB installed
- Visual Studio 2022/2023 with .NET desktop development workload
- (Optional) SQL Server Management Studio for database inspection

## Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/your-repo/tax-calculaion-india.git
   cd tax-calculaion-india
   ```

2. Open the solution in Visual Studio or use `dotnet` CLI.

3. Configure the database connection in `appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TaxCalculatorIndia;Trusted_Connection=True;MultipleActiveResultSets=true"
     }
   }
   ```

4. Apply EF Core migrations:
   ```bash
   dotnet ef database update --project src/TaxCalculator.Data/TaxCalculator.Data.csproj
   ```

5. Run the app:
   - From Visual Studio, set `TaxCalculator.App` as the startup project and launch.
   - Or run from CLI:
     ```bash
     dotnet run --project src/TaxCalculator.App/TaxCalculator.App.csproj
     ```

## Using the App

1. Enter your gross salary and other income values.
2. Add deductions such as professional tax, HRA exemption, and investments.
3. Choose to compare both regimes or select one regime.
4. Click `Calculate` to view side-by-side results for old and new tax regimes.
5. Review the recommended regime and the tax difference summary.

## Validation

- The app will flag missing or invalid fields before calculation.
- Friendly help text appears for each required field to explain Indian tax context.

## Notes

- This app stores data locally in SQL Server Express / LocalDB.
- Results are estimates based on current Indian tax rules and should be verified before filing.
