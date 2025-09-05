using System;
using System.Collections.Generic;
using Services.Analytics.Abstractions;
using Services.Analytics.Service.Internals;
using UnityEngine;

namespace Services.Analytics.Service
{
    public sealed class AnalyticsService : IAnalyticsService
    {
        private readonly IAnalyticsTransport transport;
        private readonly List<IAnalyticsEnricher> enrichers = new();
        private readonly Dictionary<string, object> superProperties = new();

        public bool Enabled { get; set; } = true;
        
        public AnalyticsService(IAnalyticsTransport transport)
        {
            this.transport = transport;
        }

        public void Track(IAnalyticsEvent ev)
        {
            if (!Enabled || ev == null)
            {
                return;
            }

            try
            {
                var dic = DictionaryPool.Get();

                foreach (var kv in superProperties)
                {
                    dic[kv.Key] = AnalyticsValueCoercion.Coerce(kv.Value);
                }
                
                foreach (var enricher in enrichers)
                {
                    enricher.Enrich(dic);
                }

                ev.WriteParams(dic);

                var keys = new List<string>(dic.Keys);
                
                foreach (var k in keys)
                {
                    dic[k] = AnalyticsValueCoercion.Coerce(dic[k]);
                }

                transport.Send(ev.EventName, dic);

                DictionaryPool.Release(dic);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Analytics] Track error: {ex.Message}");
            }
        }

        public void TrackMany(IEnumerable<IAnalyticsEvent> events)
        {
            if (events == null)
            {
                return;
            }

            foreach (var ev in events)
            {
                Track(ev);
            }
        }

        public void SetSuperProperty(string key, object value)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            superProperties[key] = value;
        }

        public bool RemoveSuperProperty(string key)
        {
            return superProperties.Remove(key);
        }

        public void ClearSuperProperties()
        {
            superProperties.Clear();
        }

        public void AddEnricher(IAnalyticsEnricher enricher)
        {
            if (enricher == null)
            {
                return;
            }

            if (!enrichers.Contains(enricher))
            {
                enrichers.Add(enricher);
            }
        }

        public bool RemoveEnricher(IAnalyticsEnricher enricher)
        {
            return enrichers.Remove(enricher);
        }

        public void Flush()
        {
            if (!Enabled)
            {
                return;
            }

            transport.Flush();
        }
    }
}