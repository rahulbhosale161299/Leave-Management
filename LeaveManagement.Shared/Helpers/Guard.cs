using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Shared.Helpers
{
    public static class Guard
    {
        public static T AgainstNull<T>(T? value, string parameterName) where T : class
        {
            if (value == null)
                throw new ArgumentNullException(parameterName, $"{parameterName} cannot be null");
            return value;
        }

        public static string AgainstNullOrEmpty(string? value, string parameterName)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException($"{parameterName} cannot be null or empty", parameterName);
            return value;
        }

        public static string AgainstNullOrWhiteSpace(string? value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{parameterName} cannot be null or whitespace", parameterName);
            return value;
        }

        public static int AgainstZeroOrNegative(int value, string parameterName)
        {
            if (value <= 0)
                throw new ArgumentException($"{parameterName} must be greater than zero", parameterName);
            return value;
        }

        public static DateTime AgainstPastDate(DateTime value, string parameterName)
        {
            if (value.Date < DateTime.Today)
                throw new ArgumentException($"{parameterName} cannot be in the past", parameterName);
            return value;
        }
    }
}
