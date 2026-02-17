using System;

namespace LeaveManagement.Shared.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTime StartOfDay(this DateTime date) => date.Date;

        public static DateTime EndOfDay(this DateTime date) => date.Date.AddDays(1).AddTicks(-1);

        public static DateTime StartOfWeek(this DateTime date, DayOfWeek startOfWeek = DayOfWeek.Monday)
        {
            var diff = (7 + (date.DayOfWeek - startOfWeek)) % 7;
            return date.AddDays(-1 * diff).Date;
        }

        public static DateTime EndOfWeek(this DateTime date, DayOfWeek startOfWeek = DayOfWeek.Monday)
        {
            return date.StartOfWeek(startOfWeek).AddDays(6).EndOfDay();
        }

        // Fixed: Using explicit DateTime constructor
        public static DateTime StartOfMonth(this DateTime date) => new DateTime(date.Year, date.Month, 1);

        // Fixed: Using explicit DateTime constructor with proper end of month calculation
        public static DateTime EndOfMonth(this DateTime date)
        {
            // Get the last day of the month
            int lastDay = DateTime.DaysInMonth(date.Year, date.Month);
            return new DateTime(date.Year, date.Month, lastDay, 23, 59, 59, 999);
        }

        // Fixed: Using explicit DateTime constructor
        public static DateTime StartOfYear(this DateTime date) => new DateTime(date.Year, 1, 1);

        // Fixed: Using explicit DateTime constructor with proper end of year calculation
        public static DateTime EndOfYear(this DateTime date)
        {
            return new DateTime(date.Year, 12, 31, 23, 59, 59, 999);
        }

        public static int GetAge(this DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}