using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Models.IFSModels;
using IntegrationName_FA_TypeOfOrchestrator.Repositories.Interfaces;
using IntegrationName_FA_TypeOfOrchestrator.Services.Interfaces;
using OneOf;

namespace IntegrationName_FA_TypeOfOrchestrator.Services;

public class FunctionalObjectService(IFunctionalObjectRepository functionalObjectRepository) : IFunctionalObjectService
{
    private readonly IFunctionalObjectRepository _functionalObjectRepository = functionalObjectRepository;

    public async Task<OneOf<IError, FunctionalObject>> GetFunctionalObject(string mchCode)
    {
        var result = await _functionalObjectRepository.GetFunctionalObject(mchCode);
        if (result.IsT0) return OneOf<IError, FunctionalObject>.FromT0(result.AsT0);

        if (result.IsT1 && result.AsT1.Count == 0)
        {
            var fallbackResult = await _functionalObjectRepository.GetFunctionalObjectFallback(mchCode);
            if (fallbackResult.IsT0) return OneOf<IError, FunctionalObject>.FromT0(fallbackResult.AsT0);

            return fallbackResult.AsT1.FirstOrDefault() ?? new FunctionalObject();
        }

        return result.AsT1.FirstOrDefault() ?? new FunctionalObject();
    }
}
