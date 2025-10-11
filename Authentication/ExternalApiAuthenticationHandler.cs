namespace cis_csharp.Authentication;

using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Text.Encodings.Web;

using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication;
using cis_csharp.Dtos;
using System.Text.Json;

public class ExternalApiAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ExternalApiAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        HttpClient httpClient,
        IConfiguration configuration) : base(options, logger, encoder, clock)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
            return AuthenticateResult.Fail("Missing Authorization header");

        var authHeader = Request.Headers.Authorization.ToString();

        if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.Fail("Invalid Authorization scheme");

        var token = authHeader.Substring("Bearer ".Length).Trim();

        if (string.IsNullOrEmpty(token))
            return AuthenticateResult.Fail("Missing token");

        try
        {
            var currentUser = await GetUserInfoFromValidationApi(token);

            if (currentUser == null)
                return AuthenticateResult.Fail("Invalid token");

            var claims = new List<Claim>
            {
                new("Id", currentUser.Id),
                new("Name", currentUser.Name),
                new("Username", currentUser.Username),
                new("token", token)
            };

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
        catch (Exception ex)
        {
            return AuthenticateResult.Fail($"Token validation failed: {ex.Message}");
        }
    }

    private async Task<UserDto?> GetUserInfoFromValidationApi(string token)
    {
        try
        {
            var validationEndpoint = _configuration["AuthApi:ValidationEndpoint"];
            var request = new HttpRequestMessage(HttpMethod.Get, validationEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();
            var userInfo = JsonSerializer.Deserialize<UserDto>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return userInfo;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}