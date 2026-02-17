using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LeaveManagement.Shared.Extensions
{
    public static class StringExtensions
    {
        public static bool IsNullOrEmpty(this string? value) => string.IsNullOrEmpty(value);

        public static bool IsNullOrWhiteSpace(this string? value) => string.IsNullOrWhiteSpace(value);

        public static bool IsValidEmail(this string email)
        {
            if (email.IsNullOrEmpty()) return false;
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        public static string Truncate(this string value, int maxLength)
        {
            if (value.IsNullOrEmpty()) return value;
            return value.Length <= maxLength ? value : value[..maxLength] + "...";
        }

        public static string ToCamelCase(this string value)
        {
            if (value.IsNullOrEmpty()) return value;
            return char.ToLowerInvariant(value[0]) + value[1..];
        }

        public static string ToSnakeCase(this string value)
        {
            if (value.IsNullOrEmpty()) return value;
            return string.Concat(value.Select((x, i) =>
                i > 0 && char.IsUpper(x) ? "_" + x.ToString() : x.ToString())).ToLower();
        }
    }
}
