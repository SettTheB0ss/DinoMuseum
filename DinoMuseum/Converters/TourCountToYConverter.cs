using System;
using System.Globalization;
using System.Windows.Data;

namespace DinoMuseum.Converters
{
    public class TourCountToYConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                double chartHeight = 160.0;
                double maxCount = 10.0;
                return -(count / maxCount * chartHeight);
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}