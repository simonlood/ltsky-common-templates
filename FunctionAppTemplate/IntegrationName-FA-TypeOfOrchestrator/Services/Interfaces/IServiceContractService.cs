using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Services.Interfaces;

public interface IServiceContractService
{
    Task<OneOf<IError, ServiceContract>> GetServiceContract(string objMchCode, string objContract, string workTypeId);
}

