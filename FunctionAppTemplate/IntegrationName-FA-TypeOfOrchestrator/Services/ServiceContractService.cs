using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using IntegrationName_FA_TypeOfOrchestrator.Repositories.Interfaces;
using IntegrationName_FA_TypeOfOrchestrator.Services.Interfaces;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Services;

public sealed class ServiceContractService(
    IServiceContractRepository serviceContractRepository) : IServiceContractService
{
    private readonly IServiceContractRepository _serviceContractRepository = serviceContractRepository;

    public async Task<OneOf<IError, ServiceContract>> GetServiceContract(
        string objMchCode,
        string objContract,
        string workTypeId)
    {
        var result = await _serviceContractRepository.GetServiceContract(
            objMchCode,
            objContract,
            workTypeId);

        // If API Error return error
        if (result.IsT0) return OneOf<IError, ServiceContract>.FromT0(result.AsT0);

        // Return result or empty contract
        return result.AsT1.FirstOrDefault() ?? new ServiceContract();
    }
}