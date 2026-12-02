using System;
using System.Globalization;
using System.Windows.Data;

namespace Clipper.Infrastructure.UI;

public class SubtractConverter : IValueConverter, IMultiValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double total && double.TryParse(parameter?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double subtract))
        {
            double result = total - subtract;
            return result > 0 ? result : double.NaN;
        }

        return double.NaN;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length > 0 && values[0] is double totalWidth && totalWidth > 0)
        {
            double sub = 0;
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] is double w && !double.IsNaN(w) && w > 0)
                {
                    sub += (w - 1);
                }
            }

            double result = totalWidth - sub;
            return result > 0 ? result : double.NaN;
        }

        return double.NaN;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
