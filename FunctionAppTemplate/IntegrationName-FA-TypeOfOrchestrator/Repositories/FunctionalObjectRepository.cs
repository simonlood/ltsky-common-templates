using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Extensions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using IntegrationName_FA_TypeOfOrchestrator.Repositories.Interfaces;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Repositories;

public class FunctionalObjectRepository(IHttpClientFactory factory) : IFunctionalObjectRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSService");

    /*
        IMPORTANT CHANGE REQUEST URI IN GetFunctionalObject to 'MchCodeUri' in IFSFunctions/CustomerConfig.json
    
        IMPORTANT CHANGE REQUEST URI IN GetFunctionalObjectFallback and change 'AZURGAVLEB' to customer name

    */


    public async Task<OneOf<IError, List<FunctionalObject>>> GetFunctionalObject(string mchCode)
    {
        string requestUri = $"FunctionalObject?" +
            $"$filter=(startswith(MchCode,'F') and contains(MchCode,'{mchCode}')) and OperationalStatusDb eq 'IN_OPERATION'" +
            $"&$top=1";

        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseOrThrowException<List<FunctionalObject>>("GetFunctionalObject");
    }

    public async Task<OneOf<IError, List<FunctionalObject>>> GetFunctionalObjectFallback(string mchCode)
    {
        string requestUri = $"FunctionalObject?$filter=MchCode eq 'AZURGAVLEB'&" + $"$top=1";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseOrThrowException<List<FunctionalObject>>("GetFunctionalObjectFallback");
    }
}
