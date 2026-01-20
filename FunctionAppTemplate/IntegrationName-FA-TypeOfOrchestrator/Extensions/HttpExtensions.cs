using IntegrationName_FA_TypeOfOrchestrator.Abstractions;
using IntegrationName_FA_TypeOfOrchestrator.Common;
using OneOf;
using System.Text.Json;

namespace IntegrationName_FA_TypeOfOrchestrator.Extensions;

public static class HttpExtensions
{
    /// <summary>
    /// Deserializing http content into T or returning APIError on failure.
    /// </summary>
    /// <typeparam name="T?"></typeparam>
    /// <param name="response"></param>
    /// <param name="methodName"></param>
    /// <returns></returns>
    public async static Task<OneOf<IError, T>> HandleResponseOrThrowException<T>(
        this HttpResponseMessage response,
        string methodName)
        where T : class
    {
        var stringResponse = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            var deserializedObj = JsonSerializer.Deserialize<T>(stringResponse);
            
            if (deserializedObj != null)
            {
                return deserializedObj;
            }
        }

        return new APIError($" Request failed at: {methodName}. Error: {stringResponse}");
    }
}
