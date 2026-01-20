using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Repositories.Interfaces;

public interface IFunctionalObjectRepository
{
    Task<OneOf<IError, List<FunctionalObject>>> GetFunctionalObject(string mchCode);
    Task<OneOf<IError, List<FunctionalObject>>> GetFunctionalObjectFallback(string mchCode);
}
