using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DinoMuseum.Converters
{
    public class NullToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
                return new SolidColorBrush(Color.FromArgb(255, 245, 239, 220)); 
            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}