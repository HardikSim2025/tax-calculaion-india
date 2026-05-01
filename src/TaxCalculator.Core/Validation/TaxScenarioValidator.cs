using FluentValidation;
using TaxCalculator.Core.Models;

namespace TaxCalculator.Core.Validation;

public sealed class TaxScenarioValidator : AbstractValidator<TaxScenario>
{
    public TaxScenarioValidator()
    {
        RuleFor(x => x.GrossSalary)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Gross salary must be zero or positive.");

        RuleFor(x => x.OtherIncome)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Other income must be zero or positive.");

        RuleFor(x => x.ProfessionalTax)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Professional tax must be zero or positive.");

        RuleFor(x => x.HraExemption)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("HRA exemption must be zero or positive.");

        RuleFor(x => x.InvestmentDeductions)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Investment deductions must be zero or positive.");

        RuleFor(x => x.StandardDeduction)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Standard deduction must be zero or positive.");

        RuleFor(x => x.OtherDeductions)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Other deductions must be zero or positive.");

        RuleFor(x => x)
            .Must(HaveNonZeroIncomeOrDeductions)
            .WithMessage("Please enter at least one income or deduction value.");

        RuleFor(x => x)
            .Must(HaveValidDeductionTotals)
            .WithMessage("Deductions should not reduce taxable income below zero with unreasonable values.");
    }

    private static bool HaveNonZeroIncomeOrDeductions(TaxScenario model)
    {
        return model.GrossSalary > 0m || model.OtherIncome > 0m || model.ProfessionalTax > 0m || model.HraExemption > 0m || model.InvestmentDeductions > 0m || model.OtherDeductions > 0m;
    }

    private static bool HaveValidDeductionTotals(TaxScenario model)
    {
        var totalDeductions = model.ProfessionalTax + model.HraExemption + model.InvestmentDeductions + model.StandardDeduction + model.OtherDeductions;
        var grossIncome = model.GrossSalary + model.OtherIncome;
        return totalDeductions <= grossIncome + 100000m;
    }
}
