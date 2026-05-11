using F1Tips.Shared.Dto;
using F1Tips.Web.Serivces.Abstract;
using System.Net.Http.Json;

namespace F1Tips.Web.Serivces;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterDto registerModel)
    {
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/AuthController/register", registerModel);

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<AuthResponse>();

        string msg = await response.Content.ReadAsStringAsync();
        throw new Exception(string.IsNullOrWhiteSpace(msg)
            ? $"Register failed ({(int)response.StatusCode})"
            : msg);
    }
    public async Task<AuthResponse?> LoginAsync(LoginDto loginModel)
    {
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/AuthController/login", loginModel);

        if (response.IsSuccessStatusCode)
        {
            return await
                 response.Content.ReadFromJsonAsync<AuthResponse>();
        }
        return null;
    }
}
