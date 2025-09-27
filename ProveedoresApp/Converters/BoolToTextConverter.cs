using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace ProveedoresApp.Converters;

public class BoolToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var param = (parameter as string)?.Split(';');
        if (param == null || param.Length != 2)
            return string.Empty;

        return (value is bool b && b) ? param[0] : param[1];
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}