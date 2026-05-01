namespace TaxCalculator.App.Models;

public sealed class TaxResultViewModel
{
    public decimal OldRegimeTax { get; set; }
    public decimal NewRegimeTax { get; set; }
    public decimal TaxDifference { get; set; }
    public string RecommendedRegime { get; set; } = string.Empty;
    public decimal OldTaxableIncome { get; set; }
    public decimal NewTaxableIncome { get; set; }
    public string SummaryText { get; set; } = string.Empty;
}
