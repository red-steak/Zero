using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;
using Avalonia.Data.Converters;
using DiaryApp.Enums;
using Markdig.Renderers;

namespace DiaryApp.Converters
{
    internal class CravingConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            double val = value is double v ? v : 0.0;
            Dictionary<int, string> d = [];
            d.Add(-120, "relaps / recidiva");
            d.Add(-90, "strašné chutě");
            d.Add(-60, "velké chutě");
            d.Add(-30, "střední chutě");
            d.Add(0, "mírné chutě");
            d.Add(30, "minimum chutí");
            d.Add(60, "vyjímečně myšlenka");
            d.Add(90, "prakticky bez chutí");
            d.Add(120, "naprostý zen");

            int selector = (int)Math.Round((decimal)(val / 30)) * 30; 

            return d[selector];
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return new Avalonia.Data.BindingNotification(value);
        }
    }
}
