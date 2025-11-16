using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitConversionLib
{
    public class ConvertDataSize
    {
        // 10^3
        public static double BytesToKilobytes(double bytes) => bytes / 1024;
        public static double KilobytesToBytes(double kilobytes) => kilobytes * 1024;

        public static double KilobytesToMegabytes(double kilobytes) => kilobytes / 1024;
        public static double MegabytesToKilobytes(double megabytes) => megabytes * 1024;

        public static double MegabytesToGigabytes(double kilobytes) => kilobytes / 1024;
        public static double GigabytesToMegabytes(double gigabytes) => gigabytes * 1024;


        // 2^10
        public static double BytesToKiB(double bytes) => bytes / 1024;
        public static double KiBToBytes(double kiB) => kiB * 1024;

        public static double KiBToMiB(double kiB) => kiB / 1024;
        public static double MiBToKiB(double miB) => miB * 1024;

        public static double MiBToGiB(double miB) => miB / 1024;
        public static double GiBToMiB(double giB) => giB * 1024;
    }
}
