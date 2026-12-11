using System.Net.Http.Json;
using MauiTasks.Models;

namespace MauiTasks.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private const string TokenKey = "auth_token";
    private const string UserKey = "auth_user";

    public AuthService(HttpClient http)
    {
        _http = http;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("/api/auth/login", new { email, password });
        if (!response.IsSuccessStatusCode) return false;

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        if (auth == null) return false;

        await SecureStorage.SetAsync(TokenKey, auth.Token);
        await SecureStorage.SetAsync(UserKey, auth.FullName);
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth.Token);

        return true;
    }

    public async Task<bool> RegisterAsync(string email, string password, string fullName)
    {
        var response = await _http.PostAsJsonAsync("/api/auth/register",
            new { email, password, fullName });
        if (!response.IsSuccessStatusCode) return false;

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        if (auth == null) return false;

        await SecureStorage.SetAsync(TokenKey, auth.Token);
        await SecureStorage.SetAsync(UserKey, auth.FullName);
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth.Token);

        return true;
    }

    public async Task<string?> GetTokenAsync()
    {
        try { return await SecureStorage.GetAsync(TokenKey); }
        catch { return null; }
    }

    public async Task<string?> GetUserNameAsync()
    {
        try { return await SecureStorage.GetAsync(UserKey); }
        catch { return null; }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrEmpty(token);
    }

    public void Logout()
    {
        SecureStorage.Remove(TokenKey);
        SecureStorage.Remove(UserKey);
        _http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<int> GetUserIdFromTokenAsync()
    {
        var token = await GetTokenAsync();
        if (string.IsNullOrEmpty(token)) return 0;

        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);
        var userIdClaim = jwt.Claims.FirstOrDefault(c =>
            c.Type == "nameid" || c.Type.EndsWith("nameidentifier"));
        return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
    }
}