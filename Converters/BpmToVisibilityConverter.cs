using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace ResonanceVault.Converters;

public class BpmToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int bpm)
        {
            return bpm > 0;
        }
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}