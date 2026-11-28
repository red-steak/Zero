using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;
using Avalonia.Data.Converters;
using DiaryApp.Enums;
using Markdig.Renderers;

namespace DiaryApp.Converters
{
    internal class MoodConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            double val = value is double v ? v : 0.0;
            Dictionary<int, string> d = [];
            d.Add(-100, "smrt");
            d.Add(-80, "úplný průser");
            d.Add(-60, "hrůza");
            d.Add(-40, "fakt nic moc");
            d.Add(-20, "nic moc");
            d.Add(0, "neutrálně");
            d.Add(20, "celkem to jde");
            d.Add(40, "je dobře");
            d.Add(60, "spokojenost");
            d.Add(80, " velká spokojenost / štěstí");
            d.Add(100, "naprostá nirvána");

            int selector = (int)Math.Round((decimal)(val / 20)) * 20; 

            return d[selector];
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return new Avalonia.Data.BindingNotification(value);
        }
    }
}
