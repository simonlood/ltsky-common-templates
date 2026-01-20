using IntegrationName_FA_TypeOfOrchestrator.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace IntegrationName_FA_TypeOfOrchestrator.Functions;

public class OrchestratorFunctions
{
    private readonly ILogger<OrchestratorFunctions> _logger;
    private readonly IFunctionalObjectService _service;


    public OrchestratorFunctions(ILogger<OrchestratorFunctions> logger, IFunctionalObjectService service)
    {
        _logger = logger;
        _service = service; 

    }

    [Function("Greet")]
    public async Task<IActionResult> Greet(
        [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        var result = await _service.GetFunctionalObject("mchCode");

        return result.Match<IActionResult>(
           error =>
           {
               _logger.LogWarning("Error occurred at {ErrorTime}: {ErrorMessage}",
                   DateTime.UtcNow,
                   error.ErrorMessage);

               return new BadRequestObjectResult(error);
           },
           success =>
           {
               return new OkObjectResult(success);
           }
        );
    }
}
