using System;
using System.Globalization;
using System.Windows.Data;

namespace DinoMuseum.Converters
{
    public class HourToColumnConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int hour)
            {
                return (hour - 10) / 2 + 1;
            }
            return 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}