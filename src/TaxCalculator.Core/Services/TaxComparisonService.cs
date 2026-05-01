using TaxCalculator.Core.Enums;
using TaxCalculator.Core.Models;

namespace TaxCalculator.Core.Services;

public sealed class TaxComparisonService
{
    private readonly ITaxCalculator _oldCalculator;
    private readonly ITaxCalculator _newCalculator;

    public TaxComparisonService(ITaxCalculator oldCalculator, ITaxCalculator newCalculator)
    {
        _oldCalculator = oldCalculator;
        _newCalculator = newCalculator;
    }

    public TaxComparisonResult Compare(TaxScenario scenario)
    {
        var oldResult = _oldCalculator.Calculate(scenario);
        var newResult = _newCalculator.Calculate(scenario);

        var comparison = new RegimeComparison
        {
            TaxScenarioId = scenario.Id,
            OldRegimeTax = oldResult.TotalTaxPayable,
            NewRegimeTax = newResult.TotalTaxPayable,
            RecommendedRegime = oldResult.TotalTaxPayable <= newResult.TotalTaxPayable ? TaxRegimeType.Old : TaxRegimeType.New,
            TaxDifference = Math.Abs(oldResult.TotalTaxPayable - newResult.TotalTaxPayable)
        };

        scenario.RegimeCalculations.Clear();
        scenario.RegimeCalculations.Add(oldResult);
        scenario.RegimeCalculations.Add(newResult);
        scenario.RegimeComparison = comparison;
        scenario.UpdatedAt = DateTime.UtcNow;

        return new TaxComparisonResult
        {
            OldRegime = oldResult,
            NewRegime = newResult,
            Comparison = comparison
        };
    }
}
