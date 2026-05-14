using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TaxCalculator.App.Models;
using TaxCalculator.App.Services;
using TaxCalculator.Core.Enums;
using TaxCalculator.Core.Models;
using TaxCalculator.Core.Services;
using TaxCalculator.Core.Validation;
using FluentValidation.Results;
using System.Collections.ObjectModel;

namespace TaxCalculator.App.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly TaxComparisonService _comparisonService;
    private readonly SessionPersistenceService _sessionService;
    private readonly TaxScenarioValidator _validator;

    public MainViewModel()
    {
        _comparisonService = new TaxComparisonService(new OldRegimeTaxCalculator(), new NewRegimeTaxCalculator());
        _sessionService = new SessionPersistenceService();
        _validator = new TaxScenarioValidator();
        CalculateCommand = new DelegateCommand(OnCalculate);
        Result = new TaxResultViewModel();
        SelectedRegime = TaxRegimeType.Old;
        SelectedCurrency = CurrencyType.INR;
        AvailableCurrencies = new ObservableCollection<CurrencyType> { CurrencyType.INR, CurrencyType.USD, CurrencyType.EUR, CurrencyType.AED };

        Task.Run(LoadLastScenarioAsync);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public DelegateCommand CalculateCommand { get; }
    public TaxResultViewModel Result { get; }
    public ObservableCollection<CurrencyType> AvailableCurrencies { get; }
    public string StatusMessage { get; private set; } = "Enter your details and click Calculate.";
    public bool HasValidationError { get; private set; }

    public decimal GrossSalary { get; set; }
    public decimal OtherIncome { get; set; }
    public decimal ProfessionalTax { get; set; }
    public decimal HraExemption { get; set; }
    public decimal InvestmentDeductions { get; set; }
    public decimal StandardDeduction { get; set; } = 50000m;
    public decimal OtherDeductions { get; set; }

    private TaxRegimeType _selectedRegime;
    public TaxRegimeType SelectedRegime
    {
        get => _selectedRegime;
        set
        {
            if (_selectedRegime == value)
            {
                return;
            }

            _selectedRegime = value;
            OnPropertyChanged();
        }
    }

    private CurrencyType _selectedCurrency;
    public CurrencyType SelectedCurrency
    {
        get => _selectedCurrency;
        set
        {
            if (_selectedCurrency == value)
            {
                return;
            }

            _selectedCurrency = value;
            OnPropertyChanged();
        }
    }
    }

    private async Task LoadLastScenarioAsync()
    {
        var scenario = await _sessionService.LoadScenarioAsync();
        if (scenario is null)
        {
            return;
        }

        GrossSalary = scenario.GrossSalary;
        OtherIncome = scenario.OtherIncome;
        ProfessionalTax = scenario.ProfessionalTax;
        HraExemption = scenario.HraExemption;
        InvestmentDeductions = scenario.InvestmentDeductions;
        StandardDeduction = scenario.StandardDeduction;
        OtherDeductions = scenario.OtherDeductions;
        SelectedRegime = scenario.SelectedRegime;

        OnPropertyChanged(string.Empty);
    }

    private async void OnCalculate()
    {
        var scenario = new TaxScenario
        {
            GrossSalary = GrossSalary,
            OtherIncome = OtherIncome,
            ProfessionalTax = ProfessionalTax,
            HraExemption = HraExemption,
            InvestmentDeductions = InvestmentDeductions,
            StandardDeduction = StandardDeduction,
            OtherDeductions = OtherDeductions,
            SelectedRegime = SelectedRegime,
            Name = "Current Scenario",
            CalculationDate = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        ValidationResult validationResult = _validator.Validate(scenario);
        if (!validationResult.IsValid)
        {
            HasValidationError = true;
            StatusMessage = string.Join(" ", validationResult.Errors.Select(x => x.ErrorMessage));
            OnPropertyChanged(nameof(StatusMessage));
            OnPropertyChanged(nameof(HasValidationError));
            return;
        }

        HasValidationError = false;
        var comparison = _comparisonService.Compare(scenario);
        Result.OldRegimeTax = comparison.OldRegime.TotalTaxPayable;
        Result.NewRegimeTax = comparison.NewRegime.TotalTaxPayable;
        Result.TaxDifference = comparison.Comparison.TaxDifference;
        Result.RecommendedRegime = comparison.Comparison.RecommendedRegime.ToString();
        Result.OldTaxableIncome = comparison.OldRegime.TaxableIncome;
        Result.NewTaxableIncome = comparison.NewRegime.TaxableIncome;
        Result.SummaryText = comparison.Comparison.RecommendedRegime == TaxRegimeType.Old
            ? "Old regime is more favorable for this scenario."
            : "New regime is more favorable for this scenario.";

        StatusMessage = "Calculation complete. Review the results below.";
        OnPropertyChanged(nameof(Result));
        OnPropertyChanged(nameof(StatusMessage));
        await _sessionService.SaveScenarioAsync(scenario);
    }

    private void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
