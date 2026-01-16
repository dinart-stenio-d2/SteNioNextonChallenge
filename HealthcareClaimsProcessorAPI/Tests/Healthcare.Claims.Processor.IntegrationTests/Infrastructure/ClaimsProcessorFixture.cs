using Healthcare.Claims.Processor.IoC;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Healthcare.Claims.Processor.IntegrationTests.Infrastructure;

public sealed class ClaimsProcessorFixture
{
    public IServiceProvider CreateProviderForTest()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:InMemoryName"] = $"ClaimsProcessorDb_Test_{Guid.NewGuid():N}"
            })
            .Build();

        var services = new ServiceCollection();

        services.AddLogging(b => b.AddConsole().SetMinimumLevel(LogLevel.Information));
        services.AddClaimsProcessor(configuration);

        return services.BuildServiceProvider(validateScopes: true);
    }
}
