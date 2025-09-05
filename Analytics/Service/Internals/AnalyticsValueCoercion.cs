using System;
using System.Globalization;

namespace Services.Analytics.Service.Internals
{
    internal static class AnalyticsValueCoercion
    {
        public static object Coerce(object value)
        {
            if (value == null)
            {
                return "null";
            }

            if (value is Enum)
            {
                return value.ToString();
            }

            switch (value)
            {
                case string s: return s;
                case bool b: return b;
                case double d: return (double.IsNaN(d) || double.IsInfinity(d)) ? 0d : d;
                case long l: return l;
                case float f:
                    var fd = (double)f;
                    return double.IsNaN(fd) || double.IsInfinity(fd) ? 0d : fd;
                case decimal m: return (double)m;
                case sbyte sb: return (long)sb;
                case short sh: return (long)sh;
                case int i: return (long)i;
                case byte by: return (long)by;
                case ushort us: return (long)us;
                case uint ui: return (long)ui;
                case ulong ul: return ul <= long.MaxValue ? (long)ul : ul.ToString();
                case DateTime dt: return dt.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);
                case TimeSpan ts: return ts.ToString("c", CultureInfo.InvariantCulture);
                case Guid g: return g.ToString("N");
                case char c: return c.ToString();
                default:  return ToInvariantString(value);
            }
        }

        private static string ToInvariantString(object v)
        {
            return v is IFormattable f ? f.ToString(null, CultureInfo.InvariantCulture) : v.ToString();
        }
    }
}