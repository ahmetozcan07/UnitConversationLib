namespace UnitConversionLib
{
    public class ConvertDataSize
    {
        // powers of 10
        public static double BytesToKilobytes(double bytes) => bytes / 1000;
        public static double KilobytesToBytes(double kilobytes) => kilobytes * 1000;

        public static double KilobytesToMegabytes(double kilobytes) => kilobytes / 1000;
        public static double MegabytesToKilobytes(double megabytes) => megabytes * 1000;

        public static double MegabytesToGigabytes(double megabytes) => megabytes / 1000;
        public static double GigabytesToMegabytes(double gigabytes) => gigabytes * 1000;


        // powers of 2
        public static double BytesToKiB(double bytes) => bytes / 1024;
        public static double KiBToBytes(double kiB) => kiB * 1024;

        public static double KiBToMiB(double kiB) => kiB / 1024;
        public static double MiBToKiB(double miB) => miB * 1024;

        public static double MiBToGiB(double miB) => miB / 1024;
        public static double GiBToMiB(double giB) => giB * 1024;
    }
}
