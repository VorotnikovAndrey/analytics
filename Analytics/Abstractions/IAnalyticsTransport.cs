using System.Collections.Generic;

namespace Services.Analytics.Abstractions
{
    public interface IAnalyticsTransport
    {
        void Send(string eventName, Dictionary<string, object> parameters, bool forceFlush = true);
        void Flush();
    }
}