using IntegrationName_FA_TypeOfOrchestrator.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using System.Text.Json;

namespace IntegrationName_FA_TypeOfOrchestrator.Functions;

public class DataBuilderFunctions
{
    [Function("InternalizeName")]
    public async Task<IActionResult> Internalizer(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
      
        string stringData = await new StreamReader(req.Body).ReadToEndAsync();
        var exampleModel = JsonSerializer.Deserialize<ExampleModel>(stringData);

        var result = exampleModel
            .InternalizeFirstName()
            .InternalizeLastName();

        return new OkObjectResult(result);
    }
}
