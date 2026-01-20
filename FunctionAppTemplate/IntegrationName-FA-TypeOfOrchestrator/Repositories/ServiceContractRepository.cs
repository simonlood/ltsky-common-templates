using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Extensions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using IntegrationName_FA_TypeOfOrchestrator.Repositories.Interfaces;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Repositories;

public class ServiceContractRepository(IHttpClientFactory factory) : IServiceContractRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSService");

    public async Task<OneOf<IError, List<ServiceContract>>> GetServiceContract(
        string objMchCode,
        string objContract,
        string workTypeId)
    {
        string requestUri = $"ServiceContract/{objMchCode}/{objContract}/{workTypeId}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseOrThrowException<List<ServiceContract>>("GetServiceContract");
    }
}
