using System.Net.Http.Json;
using MauiTasks.Models;

namespace MauiTasks.Services;

public class TaskApiService
{
    private readonly HttpClient _http;
    private readonly AuthService _auth;

    public TaskApiService(HttpClient http, AuthService auth)
    {
        _http = http;
        _auth = auth;
    }

    private async Task EnsureAuthHeaderAsync()
    {
        if (_http.DefaultRequestHeaders.Authorization == null)
        {
            var token = await _auth.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
    }

    public async Task<List<ServerTask>> GetTasksAsync()
    {
        await EnsureAuthHeaderAsync();
        var response = await _http.GetAsync("/api/tasks");
        if (!response.IsSuccessStatusCode) return new List<ServerTask>();
        return await response.Content.ReadFromJsonAsync<List<ServerTask>>() ?? new List<ServerTask>();
    }

    public async Task<ServerTask?> CreateTaskAsync(string title, string? description, bool isCompleted)
    {
        await EnsureAuthHeaderAsync();
        var response = await _http.PostAsJsonAsync("/api/tasks", new { title, description, isCompleted });
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ServerTask>();
    }

    public async Task<bool> UpdateTaskAsync(int id, string title, string? description, bool isCompleted)
    {
        await EnsureAuthHeaderAsync();
        var response = await _http.PutAsJsonAsync($"/api/tasks/{id}",
            new { id, title, description, isCompleted });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        await EnsureAuthHeaderAsync();
        var response = await _http.DeleteAsync($"/api/tasks/{id}");
        return response.IsSuccessStatusCode;
    }
}