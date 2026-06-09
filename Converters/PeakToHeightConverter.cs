using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace ResonanceVault.Converters;

public class PeakToHeightConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is float peak)
        {
            double maxHeight = 20.0;

            double height = Math.Max(2.0, peak * maxHeight);

            return height;
        }

        return 2.0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}