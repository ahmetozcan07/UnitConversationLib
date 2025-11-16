using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitConversionLib.Tests
{
    public class DataSizeTests
    {

        // Kilobytes KB 10^3 bytes
        [Theory]
        [InlineData(1024, 1)]
        [InlineData(512, 0.5)]
        public void BytesToKilobytes_Works(double bytes, double expectedKb)
        {
            var result = ConvertDataSize.BytesToKilobytes(bytes);
            Assert.Equal(expectedKb, result, 6);
        }

        [Theory]
        [InlineData(1, 1024)]
        [InlineData(0.5, 512)]
        public void KilobytesToBytes_Works(double kb, double expectedBytes)
        {
            var result = ConvertDataSize.KilobytesToBytes(kb);
            Assert.Equal(expectedBytes, result, 6);
        }

        [Theory]
        [InlineData(1024, 1)]
        [InlineData(512, 0.5)]
        public void KilobytesToMegabytes_Works(double kb, double expectedMb)
        {
            var result = ConvertDataSize.KilobytesToMegabytes(kb);
            Assert.Equal(expectedMb, result, 6);
        }

        [Theory]
        [InlineData(1, 1024)]
        [InlineData(0.5, 512)]
        public void MegabytesToKilobytes_Works(double mb, double expectedKb)
        {
            var result = ConvertDataSize.MegabytesToKilobytes(mb);
            Assert.Equal(expectedKb, result, 6);
        }

        [Theory]
        [InlineData(1024, 1)]
        [InlineData(512, 0.5)]
        public void MegabytesToGigabytes_Works(double mb, double expectedGb)
        {
            var result = ConvertDataSize.MegabytesToGigabytes(mb);
            Assert.Equal(expectedGb, result, 6);
        }

        [Theory]
        [InlineData(1, 1024)]
        [InlineData(0.5, 512)]
        public void GigabytesToMegabytes_Works(double gb, double expectedMb)
        {
            var result = ConvertDataSize.GigabytesToMegabytes(gb);
            Assert.Equal(expectedMb, result, 6);
        }

        // Kibibyte KiB = 2^10 bytes
        // Bytes → KiB
        [Theory]
        [InlineData(1024, 1)]
        [InlineData(512, 0.5)]
        public void BytesToKiB_Works(double bytes, double expectedKiB)
        {
            var result = ConvertDataSize.BytesToKiB(bytes);
            Assert.Equal(expectedKiB, result, 6);
        }

        // KiB → Bytes
        [Theory]
        [InlineData(1, 1024)]
        [InlineData(0.5, 512)]
        public void KiBToBytes_Works(double kiB, double expectedBytes)
        {
            var result = ConvertDataSize.KiBToBytes(kiB);
            Assert.Equal(expectedBytes, result, 6);
        }

        [Theory]
        [InlineData(1024, 1)]
        [InlineData(512, 0.5)]
        public void KiBToMiB_Works(double kiB, double expectedMiB)
        {
            var result = ConvertDataSize.KiBToMiB(kiB);
            Assert.Equal(expectedMiB, result, 6);
        }

        [Theory]
        [InlineData(1, 1024)]
        [InlineData(0.5, 512)]
        public void MiBToKiB_Works(double miB, double expectedKiB)
        {
            var result = ConvertDataSize.MiBToKiB(miB);
            Assert.Equal(expectedKiB, result, 6);
        }

        [Theory]
        [InlineData(1024, 1)]
        [InlineData(512, 0.5)]
        public void MiBToGiB_Works(double miB, double expectedGiB)
        {
            var result = ConvertDataSize.MiBToGiB(miB);
            Assert.Equal(expectedGiB, result, 6);
        }

        [Theory]
        [InlineData(1, 1024)]
        [InlineData(0.5, 512)]
        public void GiBToMiB_Works(double giB, double expectedMiB)
        {
            var result = ConvertDataSize.GiBToMiB(giB);
            Assert.Equal(expectedMiB, result, 6);
        }
    }
}
