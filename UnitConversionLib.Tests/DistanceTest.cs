

namespace UnitConversionLib.Tests
{
    public class DistanceTest
    {
        [Theory]
        [InlineData(1, 0.621371)]
        [InlineData(5, 3.106855)]
        public void KmtoMiles_Works(double km, double expectedMiles)
        {
            var result = Distance.KmToMiles(km);
            Assert.Equal(expectedMiles, result, 6);
        }

        [Theory]
        [InlineData(0.621371, 1)]
        [InlineData(3.106855, 5)]
        public void MiletoKm_Works(double miles, double expectedKM)
        {
            var result = Distance.KmToMiles(miles);
            Assert.Equal(expectedKM, result, 6);
        }
    }
}
