using System.Text.Json;
using MiPrimerAPI.Models;

namespace MiPrimerAPI.Services;

public class ExternalApiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ExternalApiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<ExternalUserResponse> GetUsersAsync()
    {
        var baseUrl = _configuration["ExternalApis:ReqRes:BaseUrl"];
        var apiKey = _configuration["ExternalApis:ReqRes:ApiKey"];

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new Exception("No se encontró la URL base de la API externa.");
        }

        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "PON_AQUI_TU_API_KEY")
        {
            throw new Exception("Debes colocar tu API key de ReqRes en appsettings.json antes de probar este endpoint.");
        }

        var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}api/users?page=1");
        request.Headers.Add("x-api-key", apiKey);
        request.Headers.Add("X-Reqres-Env", "prod");

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Error al consumir la API externa de usuarios.");
        }

        var content = await response.Content.ReadAsStringAsync();

        var data = JsonSerializer.Deserialize<ExternalUserResponse>(
            content,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return data ?? new ExternalUserResponse();
    }
}
