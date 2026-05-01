using TaxCalculator.Core.Models;

namespace TaxCalculator.Core.Services;

public interface ITaxCalculator
{
    TaxRegimeCalculation Calculate(TaxScenario scenario);
}
