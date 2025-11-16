using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitConversionLib.Tests
{
    public class TimeTests
    {
        [Theory]
        [InlineData(1000, 1)]
        [InlineData(500, 0.5)]
        public void MillisecondsToSeconds_Works(double ms, double expectedSec)
        {
            var result = ConvertTime.MillisecondsToSeconds(ms);
            Assert.Equal(expectedSec, result, 6);
        }

        [Theory]
        [InlineData(1, 1000)]
        [InlineData(0.5, 500)]
        public void SecondsToMilliseconds_Works(double sec, double expectedMs)
        {
            var result = ConvertTime.SecondsToMilliseconds(sec);
            Assert.Equal(expectedMs, result, 6);
        }

        [Theory]
        [InlineData(60, 1)]
        [InlineData(30, 0.5)]
        public void SecondsToMinutes_Works(double seconds, double expectedMinutes)
        {
            var result = ConvertTime.SecondsToMinutes(seconds);
            Assert.Equal(expectedMinutes, result, 6);
        }

        [Theory]
        [InlineData(1, 60)]
        [InlineData(0.5, 30)]
        public void MinutesToSeconds_Works(double minutes, double expectedSeconds)
        {
            var result = ConvertTime.MinutesToSeconds(minutes);
            Assert.Equal(expectedSeconds, result, 6);
        }

        [Theory]
        [InlineData(60, 1)]
        [InlineData(30, 0.5)]
        public void MinutesToHours_Works(double minutes, double expectedHours)
        {
            var result = ConvertTime.MinutesToHours(minutes);
            Assert.Equal(expectedHours, result, 6);
        }

        [Theory]
        [InlineData(1, 60)]
        [InlineData(0.5, 30)]
        public void HoursToMinutes_Works(double hours, double expectedMinutes)
        {
            var result = ConvertTime.HoursToMinutes(hours);
            Assert.Equal(expectedMinutes, result, 6);
        }

        [Theory]
        [InlineData(3600, 1)]
        [InlineData(1800, 0.5)]
        public void SecondsToHours_Works(double seconds, double expectedHours)
        {
            var result = ConvertTime.SecondsToHours(seconds);
            Assert.Equal(expectedHours, result, 6);
        }

        [Theory]
        [InlineData(1, 3600)]
        [InlineData(0.5, 1800)]
        public void HoursToSeconds_Works(double hours, double expectedSeconds)
        {
            var result = ConvertTime.HoursToSeconds(hours);
            Assert.Equal(expectedSeconds, result, 6);
        }

        [Theory]
        [InlineData(24, 1)]
        [InlineData(12, 0.5)]
        public void HoursToDays_Works(double hours, double expectedDays)
        {
            var result = ConvertTime.HoursToDays(hours);
            Assert.Equal(expectedDays, result, 6);
        }

        [Theory]
        [InlineData(1, 24)]
        [InlineData(0.5, 12)]
        public void DaysToHours_Works(double days, double expectedHours)
        {
            var result = ConvertTime.DaysToHours(days);
            Assert.Equal(expectedHours, result, 6);
        }

        [Theory]
        [InlineData(1, 365.2425)]
        [InlineData(0.5, 182.62125)]
        public void YearsToDays_Works(double years, double expectedDays)
        {
            var result = ConvertTime.YearsToDays(years);
            Assert.Equal(expectedDays, result, 6);
        }

        [Theory]
        [InlineData(365.2425, 1)]
        [InlineData(182.62125, 0.5)]
        public void DaysToYears_Works(double days, double expectedYears)
        {
            var result = ConvertTime.DaysToYears(days);
            Assert.Equal(expectedYears, result, 6);
        }
    }
}
