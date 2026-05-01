using TaxCalculator.Core.Models;

namespace TaxCalculator.Core.Services;

public sealed class TaxComparisonResult
{
    public TaxRegimeCalculation OldRegime { get; init; } = null!;
    public TaxRegimeCalculation NewRegime { get; init; } = null!;
    public RegimeComparison Comparison { get; init; } = null!;
}
