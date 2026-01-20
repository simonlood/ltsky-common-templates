using IntegrationName_FA_TypeOfOrchestrator.Services.Interfaces;
using IntegrationName_FA_TypeOfOrchestrator.Services;
using Microsoft.Extensions.DependencyInjection;
using IntegrationName_FA_TypeOfOrchestrator.Repositories.Interfaces;
using IntegrationName_FA_TypeOfOrchestrator.Repositories;

namespace IntegrationName_FA_TypeOfOrchestrator;

public static class DependencyInjection
{
    public static void AddIFSHttpClient(this IServiceCollection services)
    {
        // Add HttpClient as named service
        services.AddHttpClient("IFSService").ConfigureHttpClient(cfg =>
        {
            cfg.DefaultRequestHeaders.Clear();
            cfg.DefaultRequestHeaders.Add("x-api-key", Environment.GetEnvironmentVariable("x-api-key"));
            cfg.DefaultRequestHeaders.Add("ConsumerId", Environment.GetEnvironmentVariable("ConsumerId"));
            cfg.DefaultRequestHeaders.Add("ConsumerName", Environment.GetEnvironmentVariable("ConsumerName"));
            cfg.BaseAddress = new Uri(Environment.GetEnvironmentVariable("IFSServiceUri")!);
        });
    }

    // Add repositories to the container
    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IFunctionalObjectRepository, FunctionalObjectRepository>();
        services.AddScoped<IServiceContractRepository, ServiceContractRepository>();

    }

    // Add servies to the container
    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IFunctionalObjectService, FunctionalObjectService>();
        services.AddScoped<IServiceContractService, ServiceContractService>();

    }


}
