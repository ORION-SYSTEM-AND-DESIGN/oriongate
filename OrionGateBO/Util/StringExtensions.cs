using System;

namespace OrionGateBO
{
    public static class StringExtensions
    {
        public static string ToGuid(this string value)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        }

        public static string ToGuid(this int value)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value.ToString()));
        }
        public static int GuidToInt(this string value)
        {
            return int.Parse(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value)));
        }

    }
}
