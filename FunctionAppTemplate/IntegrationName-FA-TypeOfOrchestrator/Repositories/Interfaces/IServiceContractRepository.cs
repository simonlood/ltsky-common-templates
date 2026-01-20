using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Repositories.Interfaces;

public interface IServiceContractRepository
{
    Task<OneOf<IError, List<ServiceContract>>> GetServiceContract(string objMchCode, string objContract, string workTypeId);
}
