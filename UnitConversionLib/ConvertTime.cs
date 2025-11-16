using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitConversionLib
{
    public class ConvertTime
    {
        public static double MillisecondsToSeconds(double ms) => ms / 1000;
        public static double SecondsToMilliseconds(double sec) => sec * 1000;

        public static double SecondsToMinutes(double sec) => sec / 60;
        public static double MinutesToSeconds(double min) => min * 60;

        public static double MinutesToHours(double min) => min / 60;
        public static double HoursToMinutes(double hours) => hours * 60;

        public static double SecondsToHours(double sec) => sec / 3600;
        public static double HoursToSeconds(double hours) => hours * 3600;

        public static double HoursToDays(double hours) => hours / 24;
        public static double DaysToHours(double days) => days * 24;

        public static double YearsToDays(double years) => years * 365.2425;
        public static double DaysToYears(double days) => days / 365.2425;
    }
}
