

namespace UnitConversionLib.Tests;

public class TemperatureTests
{
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    public void CelsiusToFahrenheit_Works(double celsius, double expectedF)
    {
        var result = ConvertTemperature.CelsiusToFahrenheit(celsius);
        Assert.Equal(expectedF, result, 2);
    }

    [Theory]
    [InlineData(32, 0)]
    [InlineData(212, 100)]
    [InlineData(-40, -40)]
    public void FahrenheitToCelsius_Works(double fahrenheit, double expectedC)
    {
        var result = ConvertTemperature.FahrenheitToCelsius(fahrenheit);
        Assert.Equal(expectedC, result, 2);
    }

    [Theory]
    [InlineData(0, 273.15)]
    [InlineData(1, 274.15)]
    public void CelsiusToKelvin_Works(double celsius, double expectedK)
    {
        var result = ConvertTemperature.CelsiusToKelvin(celsius);
        Assert.Equal(expectedK, result, 2);
    }

    [Theory]
    [InlineData(0, -273.15)]
    [InlineData(250, -23.15)]
    public void KelvinToCelsius_Works(double celsius, double expectedC)
    {
        var result = ConvertTemperature.KelvinToCelsius(celsius);
        Assert.Equal(expectedC, result, 2);
    }

    [Theory]
    [InlineData(1, 255.927778)]
    [InlineData(0, 255.372222)]
    public void FahrenheitToKelvin_Works(double celsius, double expectedK)
    {
        var result = ConvertTemperature.FahrenheitToKelvin(celsius);
        Assert.Equal(expectedK, result, 2);
    }

    [Theory]
    [InlineData(0, -459.67)]
    [InlineData(1, -457.87)]
    public void KelvinToFahrenheit_Works(double celsius, double expectedF)
    {
        var result = ConvertTemperature.KelvinToFahrenheit(celsius);
        Assert.Equal(expectedF, result, 2);
    }
}
