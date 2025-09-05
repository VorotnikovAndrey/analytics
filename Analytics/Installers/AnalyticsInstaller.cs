using Services.Analytics.Abstractions;
using Services.Analytics.Enrichers;
using Services.Analytics.Service;
using Services.Analytics.Transports;
using Zenject;

namespace Services.Analytics.Installers
{
    public sealed class AnalyticsInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IAnalyticsTransport>().To<UgsAnalyticsTransport>().AsSingle();
            Container.Bind<IAnalyticsService>().To<AnalyticsService>().AsSingle().NonLazy();
            Container.Bind<IAnalyticsEnricher>().To<AppContextEnricher>().AsSingle();

            var analytics = Container.Resolve<IAnalyticsService>();
            var enrichers = Container.ResolveAll<IAnalyticsEnricher>();

            foreach (var e in enrichers)
            {
                analytics.AddEnricher(e);
            }
        }
    }
}