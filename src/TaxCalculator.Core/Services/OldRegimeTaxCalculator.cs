using TaxCalculator.Core.Enums;
using TaxCalculator.Core.Models;

namespace TaxCalculator.Core.Services;

public sealed class OldRegimeTaxCalculator : ITaxCalculator
{
    private static readonly (decimal Limit, decimal Rate)[] Slabs =
    {
        (250000m, 0m),
        (500000m, 0.05m),
        (1000000m, 0.20m),
        (decimal.MaxValue, 0.30m)
    };

    public TaxRegimeCalculation Calculate(TaxScenario scenario)
    {
        var taxableIncome = CalculateTaxableIncome(scenario);
        var taxBeforeCess = CalculateTax(taxableIncome);
        var cess = taxBeforeCess * 0.04m;
        return new TaxRegimeCalculation
        {
            TaxScenarioId = scenario.Id,
            RegimeType = TaxRegimeType.Old,
            TaxableIncome = Math.Max(taxableIncome, 0m),
            TaxBeforeCess = taxBeforeCess,
            HealthAndEducationCess = cess,
            TotalTaxPayable = taxBeforeCess + cess,
            EffectiveRate = taxableIncome > 0m ? Math.Round((taxBeforeCess + cess) / taxableIncome * 100m, 2) : 0m
        };
    }

    private static decimal CalculateTaxableIncome(TaxScenario scenario)
    {
        var deductions = scenario.StandardDeduction + scenario.ProfessionalTax + scenario.HraExemption + scenario.InvestmentDeductions + scenario.OtherDeductions;
        return scenario.GrossSalary + scenario.OtherIncome - deductions;
    }

    private static decimal CalculateTax(decimal taxableIncome)
    {
        decimal tax = 0m;
        decimal remaining = Math.Max(taxableIncome, 0m);
        decimal lower = 0m;

        foreach (var slab in Slabs)
        {
            var slabAmount = Math.Min(remaining, slab.Limit - lower);
            if (slabAmount <= 0m)
            {
                lower = slab.Limit;
                continue;
            }

            tax += slabAmount * slab.Rate;
            remaining -= slabAmount;
            lower = slab.Limit;

            if (remaining <= 0m)
            {
                break;
            }
        }

        return Math.Round(tax, 2);
    }
}
