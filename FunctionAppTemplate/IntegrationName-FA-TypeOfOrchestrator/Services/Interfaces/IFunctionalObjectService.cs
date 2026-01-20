using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Services.Interfaces;

public interface IFunctionalObjectService
{
    
    Task<OneOf<IError, FunctionalObject>> GetFunctionalObject(string mchCode);
}
