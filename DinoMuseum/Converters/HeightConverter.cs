using System;
using System.Globalization;
using System.Windows.Data;

namespace DinoMuseum.Converters
{
    public class HeightConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int visitorsCount)
            {
                return Math.Min(visitorsCount / 2, 200);
            }
            return 50;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}