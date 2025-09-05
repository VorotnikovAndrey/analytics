using System.Collections.Generic;

namespace Services.Analytics.Abstractions
{
    public interface IAnalyticsService
    {
        bool Enabled { get; set; }
        
        void Track(IAnalyticsEvent ev);
        void TrackMany(IEnumerable<IAnalyticsEvent> events);
        void SetSuperProperty(string key, object value);
        bool RemoveSuperProperty(string key);
        void ClearSuperProperties();
        void AddEnricher(IAnalyticsEnricher enricher);
        bool RemoveEnricher(IAnalyticsEnricher enricher);
        void Flush();
    }
}