using Microsoft.Extensions.DependencyInjection;
using Orleans.TestingHost;
using Sample.Grains;

namespace Sample.Tests;

public sealed class TestSiloConfigurator : ISiloConfigurator
{
    public static readonly RecordingNotificationPublisher SharedPublisher = new();

    public void Configure(ISiloBuilder silo)
    {
        silo.AddMemoryGrainStorage("loyalty");
        silo.AddMemoryGrainStorageAsDefault();
        silo.ConfigureServices(services =>
        {
            services.AddSingleton<INotificationPublisher>(SharedPublisher);
        });
    }
}
