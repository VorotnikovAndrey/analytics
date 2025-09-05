using System.Collections.Generic;

namespace Services.Analytics.Abstractions
{
    public interface IAnalyticsEvent
    {
        string EventName { get; }
        void WriteParams(Dictionary<string, object> p);
    }
}