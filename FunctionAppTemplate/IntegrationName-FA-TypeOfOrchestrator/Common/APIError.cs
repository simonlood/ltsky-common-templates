using IntegrationName_FA_TypeOfOrchestrator.Abstractions;

namespace IntegrationName_FA_TypeOfOrchestrator.Common;

public class APIError : IError
{
    public string ErrorMessage { get; set; }
    public APIError(string errorMessage) => ErrorMessage = errorMessage;
}
