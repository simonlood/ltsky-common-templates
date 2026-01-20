using System.Text.Json;

namespace IntegrationName_FA_TypeOfOrchestrator.Extensions;

public class JsonHelper
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };

    /// <summary>
    /// Serialize T class and ignore all null values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="input"></param>
    /// <returns></returns>
    public static async Task<string> SerializeFromClassAsync<T>(T input)
    where T : class
    {
        string json = string.Empty;
        using (var stream = new MemoryStream())
        {
            await JsonSerializer.SerializeAsync(stream, input, input.GetType(), _jsonOptions);
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            json = await reader.ReadToEndAsync();
        }
        return json;
    }
}
