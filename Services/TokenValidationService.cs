namespace cis_csharp.Services;

using System.Net.Http.Headers;

public interface ITokenValidationService
{
    Task<bool> ValidateTokenAsync(string token);
}

public class TokenValidationService(HttpClient httpClient, IConfiguration configuration) : ITokenValidationService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string _authApiBaseUrl = configuration["AuthApi:BaseUrl"];

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_authApiBaseUrl}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}