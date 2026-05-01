using TaxCalculator.Core.Enums;
using TaxCalculator.Core.Models;

namespace TaxCalculator.Core.Services;

public sealed class NewRegimeTaxCalculator : ITaxCalculator
{
    private static readonly (decimal Limit, decimal Rate)[] Slabs =
    {
        (300000m, 0m),
        (600000m, 0.05m),
        (900000m, 0.10m),
        (1200000m, 0.15m),
        (1500000m, 0.20m),
        (1800000m, 0.25m),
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
            RegimeType = TaxRegimeType.New,
            TaxableIncome = Math.Max(taxableIncome, 0m),
            TaxBeforeCess = taxBeforeCess,
            HealthAndEducationCess = cess,
            TotalTaxPayable = taxBeforeCess + cess,
            EffectiveRate = taxableIncome > 0m ? Math.Round((taxBeforeCess + cess) / taxableIncome * 100m, 2) : 0m
        };
    }

    private static decimal CalculateTaxableIncome(TaxScenario scenario)
    {
        var deductions = scenario.StandardDeduction + scenario.ProfessionalTax;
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
