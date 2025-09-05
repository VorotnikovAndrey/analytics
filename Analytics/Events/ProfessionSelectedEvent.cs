using System.Collections.Generic;
using Gameplay.Player.Professions;
using Services.Analytics.Abstractions;

namespace Services.Analytics.Events
{
    public sealed class ProfessionSelectedEvent : AnalyticsEventBase
    {
        public override string EventName => "profession_selected";
        
        public ProfessionType Profession { get; }
        
        public ProfessionSelectedEvent(ProfessionType profession)
        {
            Profession = profession;
        }
        
        public override void WriteParams(Dictionary<string, object> p)
        {
            p["profession_type"] = Profession;
        }
    }
}