using System.Net.Http.Json;
using System.Text.Json;
using Client.Models;

namespace Client.Services;
public class AuthService(HttpClient http)
{
    public UserDto? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser is not null;

    public event Action? Changed;

    public async Task<string?> RegisterAsync(RegisterModel model)
    {
        try
        {
            var res = await http.PostAsJsonAsync("api/users/register", model);
            return res.IsSuccessStatusCode ? null : await ReadErrorAsync(res);
        }
        catch (HttpRequestException)
        {
            return "Could not reach the server. Please try again.";
        }
    }

    public async Task<string?> LoginAsync(LoginModel model)
    {
        try
        {
            var res = await http.PostAsJsonAsync("api/users/login", model);
            if (!res.IsSuccessStatusCode) return await ReadErrorAsync(res);

            CurrentUser = await res.Content.ReadFromJsonAsync<UserDto>();
            Changed?.Invoke();
            return null;
        }
        catch (HttpRequestException)
        {
            return "Could not reach the server. Please try again.";
        }
    }

    public async Task LogoutAsync()
    {
        try { await http.PostAsync("api/users/logout", null); }
        catch (HttpRequestException) { /* clear local state anyway */ }

        CurrentUser = null;
        Changed?.Invoke();
    }

    public async Task InitializeAsync()
    {
        try
        {
            var res = await http.GetAsync("api/users/me");
            CurrentUser = res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<UserDto>() : null;
        }
        catch (HttpRequestException)
        {
            CurrentUser = null;
        }
        Changed?.Invoke();
    }
    
    private static async Task<string> ReadErrorAsync(HttpResponseMessage res)
    {
        try
        {
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
            var root = doc.RootElement;

            if (root.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.String)
                return error.GetString()!;

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var messages = errors.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray().Select(m => m.GetString()))
                    .Where(m => !string.IsNullOrWhiteSpace(m));
                var joined = string.Join(" ", messages);
                if (joined.Length > 0) return joined;
            }
        }
        catch (JsonException) { }

        return "Something went wrong. Please try again.";
    }
}
