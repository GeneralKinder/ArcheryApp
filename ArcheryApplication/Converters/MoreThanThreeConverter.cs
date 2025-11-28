using System.Globalization;
using Microsoft.Maui.Controls;

namespace ArcheryApplication.Converters
{
    public class MoreThanThreeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int v = (int)value;
            return v > 3;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
