namespace UnitConversionLib
{
    public static class ConvertTimeExtensions
    {
        public static double MillisecondsToSeconds(this double ms) => ms / 1000;
        public static double SecondsToMilliseconds(this double sec) => sec * 1000;

        public static double SecondsToMinutes(this double sec) => sec / 60;
        public static double MinutesToSeconds(this double min) => min * 60;

        public static double MinutesToHours(this double min) => min / 60;
        public static double HoursToMinutes(this double hours) => hours * 60;

        public static double SecondsToHours(this double sec) => sec / 3600;
        public static double HoursToSeconds(this double hours) => hours * 3600;

        public static double HoursToDays(this double hours) => hours / 24;
        public static double DaysToHours(this double days) => days * 24;

        public static double YearsToDays(this double years) => years * 365.2425;
        public static double DaysToYears(this double days) => days / 365.2425;
    }
}
