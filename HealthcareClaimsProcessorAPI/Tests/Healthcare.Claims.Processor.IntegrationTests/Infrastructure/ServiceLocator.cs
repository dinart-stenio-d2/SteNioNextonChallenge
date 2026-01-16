using Microsoft.Extensions.DependencyInjection;

namespace Healthcare.Claims.Processor.IntegrationTests.Infrastructure;

public static class ServiceLocator
{
    private static IServiceProvider? _rootProvider;

    public static void SetRootProvider(IServiceProvider provider) => _rootProvider = provider;

    public static IServiceScope CreateScope()
        => (_rootProvider ?? throw new InvalidOperationException("Root ServiceProvider not initialized."))
            .CreateScope();

    public static T GetRequiredService<T>(IServiceScope scope) where T : notnull
        => scope.ServiceProvider.GetRequiredService<T>();
}

