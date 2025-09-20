using System.Text.Json;

namespace Bibliotheque.Api.Ports;

public static class JsonOptionsExtensions
{
    public static void SetBibliothequeApiJsonSerializerOptions(this JsonSerializerOptions jsonSerializerOptions)
    {
        jsonSerializerOptions.PropertyNameCaseInsensitive = true;
        jsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    }
}