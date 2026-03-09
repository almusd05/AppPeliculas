using System.Globalization;

namespace AppPeliculas.Converters
{
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            bool estiloA = (bool)value;

            return estiloA ? Colors.LightBlue : Colors.LightGray;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {

            throw new NotImplementedException();

        }
    }
}
