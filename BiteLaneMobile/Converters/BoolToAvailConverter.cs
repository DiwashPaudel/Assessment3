using System.Globalization;

namespace BiteLaneMobile.Converters;

public class BoolToAvailConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "✅ Available" : "❌ Unavailable";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
