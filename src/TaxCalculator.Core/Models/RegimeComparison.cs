using TaxCalculator.Core.Enums;

namespace TaxCalculator.Core.Models;

public sealed class RegimeComparison
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaxScenarioId { get; set; }
    public decimal OldRegimeTax { get; set; }
    public decimal NewRegimeTax { get; set; }
    public TaxRegimeType RecommendedRegime { get; set; }
    public decimal TaxDifference { get; set; }

    public TaxScenario? TaxScenario { get; set; }
}
