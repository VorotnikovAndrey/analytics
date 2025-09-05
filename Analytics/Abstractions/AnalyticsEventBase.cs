using System.Collections.Generic;

namespace Services.Analytics.Abstractions
{
    public abstract class AnalyticsEventBase : IAnalyticsEvent
    {
        public abstract string EventName { get; }
        public abstract void WriteParams(Dictionary<string, object> p);
    }
}