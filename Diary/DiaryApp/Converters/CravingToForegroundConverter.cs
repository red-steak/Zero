using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace DiaryApp.Converters
{

    public sealed class cravingToForegroundConverter : IValueConverter
    {
        public Color MinColor { get; set; } = Color.FromRgb(255, 0, 0);     // Ostrá červená (-100)
        public Color MidColor { get; set; } = Color.FromRgb(255, 215, 0);   // Volitelný střed (0) - lze změnit
        public Color MaxColor { get; set; } = Color.FromRgb(144, 238, 144); // Světle zelená (+100)

        // Pokud chceš přímý přechod červená -> světle zelená bez žlutého středu, nastav UseMidColor = false
        public bool UseMidColor { get; set; } = true;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not double num || double.IsNaN(num))
                return BindingOperations.DoNothing;

            if (double.IsNegativeInfinity(num))
                return new SolidColorBrush(MinColor);

            if (double.IsPositiveInfinity(num))
                return new SolidColorBrush(MaxColor);

            // Převod [-120 .. 120] -> [0.0 .. 1.0] s ořezáním na kraje
            double t = Math.Clamp((num + 120.0) / 240.0, 0.0, 1.0);

            Color resultColor;
            if (UseMidColor)
            {
                if (t < 0.5)
                    resultColor = Lerp(MinColor, MidColor, t * 2.0);
                else
                    resultColor = Lerp(MidColor, MaxColor, (t - 0.5) * 2.0);
            }
            else
            {
                resultColor = Lerp(MinColor, MaxColor, t);
            }

            return new SolidColorBrush(resultColor);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();

        private static Color Lerp(Color from, Color to, double t)
        {
            t = Math.Clamp(t, 0.0, 1.0);
            byte r = (byte)Math.Round(from.R + (to.R - from.R) * t);
            byte g = (byte)Math.Round(from.G + (to.G - from.G) * t);
            byte b = (byte)Math.Round(from.B + (to.B - from.B) * t);
            return Color.FromRgb(r, g, b);
        }
    }
}