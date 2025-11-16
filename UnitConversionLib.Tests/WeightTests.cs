namespace UnitConversionLib.Tests
{

    public class WeightTests
    {
        [Theory]
        [InlineData(1, 2.20462)]
        [InlineData(10, 22.0462)]
        public void KgToLb_Works(double kg, double expectedLb)
        {
            var result = ConvertWeight.KgToLb(kg);
            Assert.Equal(expectedLb, result, 5);
        }

        [Theory]
        [InlineData(2.20462, 1)]
        [InlineData(22.0462, 10)]
        public void LbToKg_Works(double lb, double expectedKg)
        {
            var result = ConvertWeight.LbToKg(lb);
            Assert.Equal(expectedKg, result, 5);
        }

        [Theory]
        [InlineData(1, 1000)]
        [InlineData(0, 0)]
        public void KgToGram_Works(double kg, double expectedGram)
        {
            var result = ConvertWeight.KgToGram(kg);
            Assert.Equal(expectedGram, result, 1);
        }

        [Theory]
        [InlineData(1000, 1)]
        [InlineData(2000, 2)]
        public void GramToKg_Works(double gram, double expectedKg)
        {
            var result = ConvertWeight.GramToKg(gram);
            Assert.Equal(expectedKg, result, 4);
        }

        [Theory]
        [InlineData(1000, 1)]
        [InlineData(0, 0)]
        public void MgToGram_Works(double mg, double expectedGram)
        {
            var result = ConvertWeight.MgToGram(mg);
            Assert.Equal(expectedGram, result, 1);
        }

        [Theory]
        [InlineData(1, 1000)]
        [InlineData(2, 2000)]
        public void GramToMg_Works(double gram, double expectedKg)
        {
            var result = ConvertWeight.GramToMg(gram);
            Assert.Equal(expectedKg, result, 4);
        }

        [Theory]
        [InlineData(28.3495, 1)]
        [InlineData(0, 0)]
        public void GramToOunce_Works(double gram, double expectedOunce)
        {
            var result = ConvertWeight.GramToOunce(gram);
            Assert.Equal(expectedOunce, result, 4);
        }

        [Theory]
        [InlineData(1, 28.3495)]
        [InlineData(0, 0)]
        public void OunceToGram_Works(double ounce, double expectedGram)
        {
            var result = ConvertWeight.OunceToGram(ounce);
            Assert.Equal(expectedGram, result, 4);
        }
    }
}
