using System;
using System.Globalization;
using System.Windows.Data;

namespace DinoMuseum.Converters
{
    public class NewExhibitsTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                if (count > 0) return $"+{count}";
                if (count < 0) return count.ToString(); 
                return "0";
            }
            return "0";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}