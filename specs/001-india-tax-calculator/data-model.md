# Data Model: India Tax Calculator Desktop App

## Entities

### TaxScenario
- `Id` (GUID)
- `Name` (string)
- `GrossSalary` (decimal)
- `OtherIncome` (decimal)
- `ProfessionalTax` (decimal)
- `HraExemption` (decimal)
- `InvestmentDeductions` (decimal)
- `StandardDeduction` (decimal)
- `OtherDeductions` (decimal)
- `SelectedRegime` (enum: Old, New, Compare)
- `CalculationDate` (DateTime)
- `CreatedAt` (DateTime)
- `UpdatedAt` (DateTime)

### TaxRegimeCalculation
- `Id` (GUID)
- `TaxScenarioId` (GUID)
- `RegimeType` (enum: Old, New)
- `TaxableIncome` (decimal)
- `TaxBeforeCess` (decimal)
- `HealthAndEducationCess` (decimal)
- `TotalTaxPayable` (decimal)
- `EffectiveRate` (decimal)

### RegimeComparison
- `Id` (GUID)
- `TaxScenarioId` (GUID)
- `OldRegimeTax` (decimal)
- `NewRegimeTax` (decimal)
- `RecommendedRegime` (enum: Old, New)
- `TaxDifference` (decimal)

## Relationships
- `TaxScenario` has one or more `TaxRegimeCalculation` records, one per regime.
- `TaxScenario` has one optional `RegimeComparison` summary record.

## Validation Rules
- Numeric fields MUST be non-negative.
- Required fields: `GrossSalary`, `SelectedRegime` (or compare mode), and at least one income or deduction input must be present.
- `InvestmentDeductions + OtherDeductions` MUST not exceed allowed deduction limits according to selected regime rules.
- `TaxableIncome` MUST be computed after deductions and cannot be negative.

## State Transitions

- `Draft` → `Calculated`: when input is validated and results are computed.
- `Calculated` → `Updated`: when the user changes inputs and recalculates.

## Notes
- The data model keeps calculation results separate from input scenario data so the UI can compare regimes without mixing input state.
- Future growth: add support for additional deduction types, multiple financial years, and scenario history.
