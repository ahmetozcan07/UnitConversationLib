

namespace UnitConversionLib.Tests;

public class TemperatureTests
{
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    public void CelsiusToFahrenheit_Works(double celsius, double expectedF)
    {
        var result = Temperature.CelsiusToFahrenheit(celsius);
        Assert.Equal(expectedF, result, 2);
    }

    [Theory]
    [InlineData(32, 0)]
    [InlineData(212, 100)]
    [InlineData(-40, -40)]
    public void FahrenheitToCelsius_Works(double fahrenheit, double expectedC)
    {
        var result = Temperature.FahrenheitToCelsius(fahrenheit);
        Assert.Equal(expectedC, result, 2);
    }
}
