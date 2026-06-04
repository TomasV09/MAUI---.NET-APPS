using MauiApp3;
using Microsoft.Maui.Controls;
using System;
using System.Globalization;
namespace MauiApp3;

public class WeatherConditionConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is WeatherCondition condition)
        {
            return condition switch
            {
                WeatherCondition.Sunny => "sun.png",
                WeatherCondition.PartlyCloudy => "partlycloudy.png",
                WeatherCondition.Cloudy => "cloud.png",
                WeatherCondition.Rainy => "rain.png",
                _ => "default.png"
            };
        }
        return "default.png";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}