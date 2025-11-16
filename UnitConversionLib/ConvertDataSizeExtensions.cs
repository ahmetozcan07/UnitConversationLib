namespace UnitConversionLib
{
    public static class ConvertDataSizeExtensions
    {
        // powers of 10
        public static double BytesToKilobytes(this double bytes) => bytes / 1024;
        public static double KilobytesToBytes(this double kilobytes) => kilobytes * 1024;

        public static double KilobytesToMegabytes(this double kilobytes) => kilobytes / 1024;
        public static double MegabytesToKilobytes(this double megabytes) => megabytes * 1024;

        public static double MegabytesToGigabytes(this double kilobytes) => kilobytes / 1024;
        public static double GigabytesToMegabytes(this double gigabytes) => gigabytes * 1024;


        // powers of 2
        public static double BytesToKiB(this double bytes) => bytes / 1024;
        public static double KiBToBytes(this double kiB) => kiB * 1024;

        public static double KiBToMiB(this double kiB) => kiB / 1024;
        public static double MiBToKiB(this double miB) => miB * 1024;

        public static double MiBToGiB(this double miB) => miB / 1024;
        public static double GiBToMiB(this double giB) => giB * 1024;
    }
}
