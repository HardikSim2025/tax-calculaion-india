using TaxCalculator.Core.Enums;

namespace TaxCalculator.Core.Models;

public sealed class TaxScenario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal OtherIncome { get; set; }
    public decimal ProfessionalTax { get; set; }
    public decimal HraExemption { get; set; }
    public decimal InvestmentDeductions { get; set; }
    public decimal StandardDeduction { get; set; } = 50000m;
    public decimal OtherDeductions { get; set; }
    public TaxRegimeType SelectedRegime { get; set; } = TaxRegimeType.Old;
    public DateTime CalculationDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TaxRegimeCalculation> RegimeCalculations { get; set; } = new List<TaxRegimeCalculation>();
    public RegimeComparison? RegimeComparison { get; set; }
}
