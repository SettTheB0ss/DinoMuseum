using System;
using System.Globalization;
using System.Windows.Data;

namespace DinoMuseum.Converters
{
    public class FullNameToShortConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string fullName && !string.IsNullOrEmpty(fullName))
            {
                var parts = fullName.Split(' ');
                if (parts.Length >= 3)
                {
                    return $"{parts[0]} {parts[1][0]}.{parts[2][0]}.";
                }
                else if (parts.Length == 2)
                {
                    return $"{parts[0]} {parts[1][0]}.";
                }
                return fullName;
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}