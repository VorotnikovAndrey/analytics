using System.Collections.Generic;
using Services.Analytics.Abstractions;
using Steamworks;

namespace Services.Analytics.Enrichers
{
    public sealed class AppContextEnricher : IAnalyticsEnricher
    {
        public void Enrich(Dictionary<string, object> p)
        {
            p["nickname"] = SteamFriends.GetPersonaName();
            p["steam_id"] = SteamUser.GetSteamID().m_SteamID.ToString();
        }
    }
}