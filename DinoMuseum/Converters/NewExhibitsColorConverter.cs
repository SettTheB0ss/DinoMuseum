using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DinoMuseum.Converters
{
    public class NewExhibitsColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                if (count > 0) return new SolidColorBrush(Color.FromArgb(255, 72, 187, 120));
                if (count < 0) return new SolidColorBrush(Color.FromArgb(255, 255, 82, 82)); 
                return new SolidColorBrush(Color.FromArgb(255, 160, 160, 160));              
            }
            return new SolidColorBrush(Colors.Gray);
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}