

namespace UnitConversionLib.Tests
{
    public class DistanceTest
    {
        [Theory]
        [InlineData(1, 0.621371)]
        [InlineData(5, 3.106855)]
        public void KmtoMiles_Works(double km, double expectedMiles)
        {
            var result = ConvertDistance.KmToMiles(km);
            Assert.Equal(expectedMiles, result, 6);
        }

        [Theory]
        [InlineData(0.621371, 1)]
        [InlineData(3.106855, 5)]
        public void MilestoKm_Works(double miles, double expectedKM)
        {
            var result = ConvertDistance.MilesToKm(miles);
            Assert.Equal(expectedKM, result, 6);
        }

        [Theory]
        [InlineData(1000, 1)]
        [InlineData(500, 0.5)]
        [InlineData(0, 0)]
        public void MeterToKm_Works(double meter, double expectedKm)
        {
            var result = ConvertDistance.MeterToKm(meter);
            Assert.Equal(expectedKm, result, 6);
        }

        [Theory]
        [InlineData(1, 1000)]
        [InlineData(0.5, 500)]
        [InlineData(0, 0)]
        public void KmToMeter_Works(double km, double expectedMeter)
        {
            var result = ConvertDistance.KmToMeter(km);
            Assert.Equal(expectedMeter, result, 6);
        }

        [Theory]
        [InlineData(1, 1.0936)]
        [InlineData(0, 0)]
        public void MeterToYard_Works(double meter, double expectedYard)
        {
            var result = ConvertDistance.MeterToYard(meter);
            Assert.Equal(expectedYard, result, 6);
        }

        [Theory]
        [InlineData(1.0936, 1)]
        [InlineData(0, 0)]
        public void YardToMeter_Works(double yard, double expectedMeter)
        {
            var result = ConvertDistance.YardToMeter(yard);
            Assert.Equal(expectedMeter, result, 6);
        }

        [Theory]
        [InlineData(1, 3.2808)]
        [InlineData(0, 0)]
        public void MeterToFoot_Works(double meter, double expectedFoot)
        {
            var result = ConvertDistance.MeterToFoot(meter);
            Assert.Equal(expectedFoot, result, 6);
        }

        [Theory]
        [InlineData(3.2808, 1)]
        [InlineData(0, 0)]
        public void FootToMeter_Works(double foot, double expectedMeter)
        {
            var result = ConvertDistance.FootToMeter(foot);
            Assert.Equal(expectedMeter, result, 6);
        }

        [Theory]
        [InlineData(1, 3)]
        [InlineData(0, 0)]
        public void YardToFoot_Works(double yard, double expectedFoot)
        {
            var result = ConvertDistance.YardToFoot(yard);
            Assert.Equal(expectedFoot, result, 6);
        }

        [Theory]
        [InlineData(3, 1)]
        [InlineData(0, 0)]
        public void FootToYard_Works(double foot, double expectedYard)
        {
            var result = ConvertDistance.FootToYard(foot);
            Assert.Equal(expectedYard, result, 6);
        }
    }
}
