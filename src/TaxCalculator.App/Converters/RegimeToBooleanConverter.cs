using System;
using System.Globalization;
using System.Windows.Data;
using TaxCalculator.Core.Enums;

namespace TaxCalculator.App.Converters;

public sealed class RegimeToBooleanConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not TaxRegimeType regime) return false;
        if (parameter is not string text) return false;

        return string.Equals(regime.ToString(), text, StringComparison.OrdinalIgnoreCase);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter is not string text || value is not bool isChecked) return Binding.DoNothing;
        if (!isChecked) return Binding.DoNothing;
        return Enum.Parse<TaxRegimeType>(text);
    }
}
