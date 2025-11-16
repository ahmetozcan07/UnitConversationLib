

namespace UnitConversionLib.Tests
{

    public class WeightTests
    {
        [Theory]
        [InlineData(1, 2.20462)]
        [InlineData(10, 22.0462)]
        public void KgToLb_Works(double kg, double expectedLb)
        {
            var result = Weight.KgToLb(kg);
            Assert.Equal(expectedLb, result, 5);
        }

        [Theory]
        [InlineData(2.20462, 1)]
        [InlineData(22.0462, 10)]
        public void LbToKg_Works(double lb, double expectedKg)
        {
            var result = Weight.LbToKg(lb);
            Assert.Equal(expectedKg, result, 5);
        }
    }
}
