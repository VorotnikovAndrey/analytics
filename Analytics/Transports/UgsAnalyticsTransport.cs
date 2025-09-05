using System.Collections.Generic;
using System.Text;
using PlayVibe;
using Services.Analytics.Abstractions;
using Unity.Services.Analytics;
using UnityEngine;

namespace Services.Analytics.Transports
{
    public sealed class UgsAnalyticsTransport : IAnalyticsTransport
    {
        public void Send(string eventName, Dictionary<string, object> parameters, bool forceFlush = true)
        {
            var ce = new CustomEvent(eventName);
            
            if (parameters != null)
            {
                foreach (var kv in parameters)
                {
                    ce[kv.Key] = kv.Value;
                }
            }

            AnalyticsService.Instance.RecordEvent(ce);
            
            Debug.Log($"[ANALYTICS] Send {eventName.AddColorTag(Color.yellow)}\nParams: {Pretty(parameters).AddColorTag(Color.yellow)}".AddColorTag(Color.cyan));

            if (forceFlush)
            {
                Flush();
            }
        }

        public void Flush()
        {
            AnalyticsService.Instance.Flush();
        }

        private static string Pretty(Dictionary<string, object> p)
        {
            if (p == null || p.Count == 0)
            {
                return "{}";
            }

            var sb = new StringBuilder(256);
            sb.Append('{');

            var first = true;
            
            foreach (var kv in p)
            {
                if (!first)
                {
                    sb.Append(", ");
                }

                first = false;
                sb.Append(kv.Key);
                sb.Append(": ");
                sb.Append(FormatValue(kv.Value));
            }

            sb.Append('}');
            
            var s = sb.ToString();

            const int limit = 3000;
            
            if (s.Length > limit)
            {
                s = s[..limit] + " …(truncated)";
            }

            return s;
        }

        private static string FormatValue(object value)
        {
            if (value == null)
            {
                return "null";
            }

            var t = value.GetType();
            
            if (t.IsEnum)
            {
                return $"\"{value}\"";
            }

            if (value is string str)
            {
                return $"\"{str}\"";
            }

            if (value is bool b)
            {
                return b ? "true" : "false";
            }

            return value.ToString();
        }
    }
}
