using Client.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;
using System.Text.Json;

namespace Client.Services;

public class CafeService
{
    public static readonly string[] VibeTags = { "Quiet", "Cozy", "Aesthetic", "Lively", "Work/Study", "Chill" };
    public static readonly string[] AmenityTags = { "Free WiFi", "Power Outlets", "Pet Friendly", "Budget Friendly", "Open Until Midnight", "Cashless Payment" };
    public static readonly string[] TasteTags = { "Sweet", "Creamy", "Nutty", "Bold", "Fruity", "Bitter", "Bland" };


    private readonly HttpClient _http;

    public CafeService(HttpClient http)
    {
        _http = http;
    }


    private const string NoServer = "Couldn't reach the server. Please try again.";

    public async Task<List<CafeSummary>> GetCafesAsync()
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<CafeSummary>>("api/cafes") ?? new();
            foreach (var cafe in list) cafe.ImageUrl = ImageSrc(cafe.ImageUrl);
            return list;
        }
        catch (HttpRequestException) { return new(); }
    }

    public async Task<CafeInfo?> GetCafeAsync(int id)
    {
        try
        {
            var cafe = await _http.GetFromJsonAsync<CafeInfo>($"api/cafes/{id}");
            if (cafe is not null)
            {
                cafe.ImageUrl = ImageSrc(cafe.ImageUrl);
                cafe.PhotoUrls = cafe.PhotoUrls.Select(u => ImageSrc(u)!).ToList();
                foreach (var drink in cafe.Menu) drink.ImageUrl = ImageSrc(drink.ImageUrl);
                foreach (var review in cafe.TopReviews) review.Date = review.Date.ToLocalTime();
            }
            return cafe;
        }
        catch (HttpRequestException) { return null; }   // not found / API down
    }

    public async Task<List<DrinkItem>> GetMenuAsync(int cafeId)
    {
        try
        {
            var menu = await _http.GetFromJsonAsync<List<DrinkItem>>($"api/cafes/{cafeId}/menu") ?? new();
            foreach (var drink in menu) drink.ImageUrl = ImageSrc(drink.ImageUrl);
            return menu;
        }
        catch (HttpRequestException) { return new(); }
    }

    // The API returns the top-rated drinks. TODO (backend): use the user's budget and location.
    public async Task<List<DrinkItem>> GetRecommendationsAsync()
    {
        try
        {
            var drinks = await _http.GetFromJsonAsync<List<DrinkItem>>("api/drinks/recommendations") ?? new();
            foreach (var drink in drinks) drink.ImageUrl = ImageSrc(drink.ImageUrl);
            return drinks;
        }
        catch (HttpRequestException) { return new(); }
    }

    // The profile is read from the API every time, so it survives a page refresh.
    // username / email are only a fallback for when the API can't be reached.
    public async Task<UserProfile> GetMyProfileAsync(string? username, string? email = null)
    {
        var profile = new UserProfile
        {
            Username = string.IsNullOrWhiteSpace(username) ? "Username" : username,
            Email = email ?? "",
            Bio = ""
        };

        try
        {
            var me = await _http.GetFromJsonAsync<MeProfile>("api/users/me");
            if (me is not null)
            {
                if (!string.IsNullOrWhiteSpace(me.Username)) profile.Username = me.Username;
                if (!string.IsNullOrWhiteSpace(me.Email)) profile.Email = me.Email;
                profile.Bio = me.Bio ?? "";
                profile.AvatarUrl = me.AvatarUrl;
                profile.CoverUrl = me.CoverUrl;
                profile.StreakDays = me.StreakDays;
            }
        }
        catch (HttpRequestException) { /* not signed in / API down: fall back to the values above */ }

        // Saved reviews come from the API (newest first). Dates arrive in UTC,
        // so convert them to the browser's time zone before the page formats them.
        try
        {
            var reviews = await _http.GetFromJsonAsync<List<ReviewSummary>>("api/reviews/mine");
            if (reviews is not null)
            {
                foreach (var review in reviews) review.Date = review.Date.ToLocalTime();
                profile.Reviews = reviews;
            }
        }
        catch (HttpRequestException) { /* not signed in / API down: show an empty archive */ }

        return profile;
    }

    // Must use the same property names as the API's UserProfileDto (matching is not case-sensitive).
    private sealed record MeProfile(
        string? Username, string? Bio, string? Email, string? AvatarUrl, string? CoverUrl, int StreakDays);

    // Uploaded photos are stored as "/uploads/..." and served by the API, not by the
    // Blazor client, so relative paths must be prefixed with the API address.
    public string ResolveUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return string.Empty;
        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            return url;

        var baseUrl = _http.BaseAddress?.ToString().TrimEnd('/') ?? "";
        return $"{baseUrl}{(url.StartsWith("/") ? url : "/" + url)}";
    }

    // Cafe covers, cafe gallery photos and food photos all go through here.
    //  - "/uploads/..." (or "uploads/...") files are served by the API, so the API address is added.
    //  - Full web addresses, and images bundled with the Blazor app (e.g. "images/bulan.jpg"),
    //    are used exactly as stored.
    //  - Stray quotes/spaces typed into the database are ignored, and an empty value stays null
    //    so <Photo> shows its placeholder.
    private string? ImageSrc(string? url)
    {
        url = url?.Trim().Trim('\'', '"').Trim().Replace('\\', '/');
        if (string.IsNullOrWhiteSpace(url)) return null;

        var isUpload = url.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)
                    || url.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase);
        return isUpload ? ResolveUrl(url) : url;
    }

    // ---------- Edit Profile (saved in the database through api/users/me/...) ----------
    // Each returns null on success, or an error message.

    public async Task<string?> UpdateProfileAsync(EditProfileForm form)
    {
        try
        {
            var response = await _http.PutAsJsonAsync("api/users/me/profile", new
            {
                Username = form.Username.Trim(),
                Bio = form.Bio?.Trim() ?? ""
            });
            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }
        catch (HttpRequestException) { return NoServer; }
    }

    // Photos are passed as data URLs for now. TODO (backend): upload the file and store its URL.
    public async Task<string?> UpdateAvatarAsync(string? photoUrl, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync("api/users/me/avatar", new { Url = photoUrl }, ct);
        return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
    }

    public async Task<string?> UpdateCoverAsync(string? photoUrl, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync("api/users/me/cover", new { Url = photoUrl }, ct);
        return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
    }

    public sealed record UploadPhotoResponse(string Url);

    public async Task<string?> UploadAvatarAsync(IBrowserFile file, CancellationToken ct = default)
    {
        const long maxBytes = 2 * 1024 * 1024;
        await using var stream = file.OpenReadStream(maxBytes, ct);

        using var content = new MultipartFormDataContent();
        using var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
        content.Add(fileContent, "file", file.Name);

        var response = await _http.PostAsync("api/users/me/avatar/upload", content, ct);
        if (!response.IsSuccessStatusCode)
            return null;

        var result = await response.Content.ReadFromJsonAsync<UploadPhotoResponse>(cancellationToken: ct);
        return result?.Url;
    }

    public async Task<string?> UploadCoverAsync(IBrowserFile file, CancellationToken ct = default)
    {
        const long maxBytes = 5 * 1024 * 1024;
        await using var stream = file.OpenReadStream(maxBytes, ct);

        using var content = new MultipartFormDataContent();
        using var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
        content.Add(fileContent, "file", file.Name);

        var response = await _http.PostAsync("api/users/me/cover/upload", content, ct);
        if (!response.IsSuccessStatusCode)
            return null;

        var result = await response.Content.ReadFromJsonAsync<UploadPhotoResponse>(cancellationToken: ct);
        return result?.Url;
    }

    public async Task<string?> UpdateEmailAsync(ChangeEmailForm form, string currentEmail)
    {
        var email = form.Email.Trim();
        if (string.Equals(email, currentEmail, StringComparison.OrdinalIgnoreCase))
            return "That is already your email address.";

        try
        {
            var response = await _http.PutAsJsonAsync("api/users/me/email", new { Email = email });
            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }
        catch (HttpRequestException) { return NoServer; }
    }

    public async Task<string?> ChangePasswordAsync(ChangePasswordForm form)
    {
        try
        {
            var response = await _http.PutAsJsonAsync("api/users/me/password", new
            {
                form.CurrentPassword,
                form.NewPassword
            });
            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }
        catch (HttpRequestException) { return NoServer; }
    }

    // Returns null on success, or an error message (same pattern as AuthService).
    public async Task<string?> SubmitCafeReviewAsync(CafeReviewForm form)
    {
        var cafe = (await GetCafesAsync()).FirstOrDefault(c => c.DisplayName == form.CafeName);
        if (cafe is null) return "Choose a cafe from the suggestions list.";

        try
        {
            var response = await _http.PostAsJsonAsync("api/reviews/cafe", new
            {
                CafeId = cafe.Id,
                form.Rating,
                form.Vibes,
                form.Amenities,
                Comment = form.Comment.Trim(),
                form.PhotoNames
            });
            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }
        catch (HttpRequestException)
        {
            return "Couldn't reach the server. Please try again.";
        }
    }

    public async Task<string?> SubmitDrinkReviewAsync(DrinkReviewForm form)
    {
        var cafe = (await GetCafesAsync()).FirstOrDefault(c => c.DisplayName == form.CafeName);
        if (cafe is null || form.DrinkId <= 0) return "Choose a cafe and a drink from the lists.";

        try
        {
            var response = await _http.PostAsJsonAsync("api/reviews/drink", new
            {
                CafeId = cafe.Id,
                form.DrinkId,
                form.Rating,
                form.Served,
                form.Tastes,
                Comment = form.Comment.Trim(),
                form.PhotoNames
            });
            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }
        catch (HttpRequestException)
        {
            return "Couldn't reach the server. Please try again.";
        }
    }

    // Turns a failed API response into one message for the form's error line.
    // Handles validation errors ({ "errors": { "Field": ["msg"] } }) and { "message": "..." }.
    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        const string fallback = "Something went wrong. Please try again.";
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return "Please sign in again.";

        try
        {
            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var root = doc.RootElement;

            // Your API's ApiError comes back as { "error": "..." } (AuthService reads the same key).
            if (root.TryGetProperty("error", out var single) && single.ValueKind == JsonValueKind.String)
                return single.GetString() ?? fallback;

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                foreach (var field in errors.EnumerateObject())
                    foreach (var message in field.Value.EnumerateArray())
                        return message.GetString() ?? fallback;

            if (root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                return m.GetString() ?? fallback;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException) { }

        return fallback;
    }
}