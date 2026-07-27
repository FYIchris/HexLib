using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Data;
using HexLib.Core;

namespace HexLib.Demo
{
    public class CubeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is HexCoordinates coords)
            {
                return $"q:{coords.Q},r:{coords.R},s:{coords.S}";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
