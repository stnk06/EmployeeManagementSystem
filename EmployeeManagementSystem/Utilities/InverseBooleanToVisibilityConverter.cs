using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace EmployeeManagementSystem.Utilities
{
    /// <summary>
    /// Конвертер, инвертирующий логическое значение в Visibility.
    /// True -> Collapsed
    /// False -> Visible
    /// </summary>
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Visibility.Collapsed : Visibility.Visible;
            }

            // Обработка привязки к Count (если Count > 0, то boolValue = true)
            if (value is int intValue)
            {
                return intValue > 0 ? Visibility.Collapsed : Visibility.Visible;
            }

            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                return visibility != Visibility.Visible;
            }
            return false;
        }
    }
}