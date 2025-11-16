namespace UnitConversionLib;

public static class ConvertTemperatureExtensions
{
    public static double CelsiusToFahrenheit(this double celsius) => celsius * 9 / 5 + 32;

    public static double FahrenheitToCelsius(this double fahrenheit) => (fahrenheit - 32) * 5 / 9;

    public static double FahrenheitToKelvin(this double fahrenheit) => (fahrenheit + 459.67) * 5 / 9;

    public static double KelvinToFahrenheit(this double kelvin) => (kelvin - 273.15) * 9 / 5 + 32;

    public static double KelvinToCelsius(this double kelvin) => kelvin - 273.15;

    public static double CelsiusToKelvin(this double celsius) => celsius + 273.15;
}
