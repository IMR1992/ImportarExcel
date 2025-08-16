using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace ImportarExcel
{
    public class IndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var row = value as DataGridRow;
            return row != null ? (row.GetIndex() + 1).ToString() : "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 