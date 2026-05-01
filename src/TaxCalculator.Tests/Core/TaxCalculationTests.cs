using TaxCalculator.Core.Enums;
using TaxCalculator.Core.Models;
using TaxCalculator.Core.Services;
using Xunit;

namespace TaxCalculator.Tests.Core;

public class TaxCalculationTests
{
    [Fact]
    public void Compare_ShouldReturnBothRegimeResultsAndRecommendation()
    {
        var scenario = new TaxScenario
        {
            GrossSalary = 1200000m,
            OtherIncome = 50000m,
            ProfessionalTax = 2000m,
            HraExemption = 150000m,
            InvestmentDeductions = 150000m,
            OtherDeductions = 20000m
        };

        var comparisonService = new TaxComparisonService(new OldRegimeTaxCalculator(), new NewRegimeTaxCalculator());
        var result = comparisonService.Compare(scenario);

        Assert.NotNull(result);
        Assert.Equal(TaxRegimeType.Old, result.OldRegime.RegimeType);
        Assert.Equal(TaxRegimeType.New, result.NewRegime.RegimeType);
        Assert.True(result.OldRegime.TotalTaxPayable >= 0m);
        Assert.True(result.NewRegime.TotalTaxPayable >= 0m);
        Assert.True(result.Comparison.TaxDifference >= 0m);
        Assert.Contains(result.Comparison.RecommendedRegime.ToString(), new[] { "Old", "New" });
    }
}
