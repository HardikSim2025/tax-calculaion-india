using TaxCalculator.Core.Enums;

namespace TaxCalculator.Core.Models;

public sealed class TaxRegimeCalculation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaxScenarioId { get; set; }
    public TaxRegimeType RegimeType { get; set; }
    public decimal TaxableIncome { get; set; }
    public decimal TaxBeforeCess { get; set; }
    public decimal HealthAndEducationCess { get; set; }
    public decimal TotalTaxPayable { get; set; }
    public decimal EffectiveRate { get; set; }

    public TaxScenario? TaxScenario { get; set; }
}
