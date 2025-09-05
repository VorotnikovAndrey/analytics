using System.Collections.Generic;

namespace Services.Analytics.Abstractions
{
    public interface IAnalyticsEnricher
    {
        void Enrich(Dictionary<string, object> p);
    }
}