using Client.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;

namespace Client.Services;

// Sample data so the pages can be built before the API endpoints exist.
//
// Every method is async on purpose. When an endpoint is ready, only the body
// of the method changes, for example:
//     return await http.GetFromJsonAsync<List<CafeSummary>>("api/coffeeshop") ?? new();
// and the pages that call it stay the same.
public class CafeService
{
    public static readonly string[] VibeTags = { "Quiet", "Cozy", "Aesthetic", "Lively", "Work/Study", "Chill" };
    public static readonly string[] AmenityTags = { "Free WiFi", "Power Outlets", "Pet Friendly", "Budget Friendly", "Open Until Midnight", "Cashless Payment" };
    public static readonly string[] TasteTags = { "Sweet", "Creamy", "Nutty", "Bold", "Fruity", "Bitter", "Bland" };

    // Kept in memory: anything you post disappears when the page is reloaded.
    private static readonly List<CafeInfo> cafes = BuildCafes();
    private static readonly List<ReviewSummary> myReviews = BuildMyReviews();
    private static int nextReviewId = 100;

    // The signed-in user's profile (sample). Null username = use the one from login.
    private static string? myUsername;
    private static string myBio = "Coffee lover from Quezon City.";
    private static string? myEmail;
    private readonly HttpClient _http;

    public CafeService(HttpClient http)
    {
        _http = http;
    }


    private static Task FakeNetwork() => Task.Delay(150);

    public async Task<List<CafeSummary>> GetCafesAsync()
    {
        await FakeNetwork();
        return cafes.Select(c => (CafeSummary)c).ToList();
    }

    public async Task<CafeInfo?> GetCafeAsync(int id)
    {
        await FakeNetwork();
        return cafes.FirstOrDefault(c => c.Id == id);
    }

    public async Task<List<DrinkItem>> GetMenuAsync(int cafeId)
    {
        await FakeNetwork();
        return cafes.FirstOrDefault(c => c.Id == cafeId)?.Menu.ToList() ?? new();
    }

    // TODO (backend): pick drinks using the user's budget and location.
    public async Task<List<DrinkItem>> GetRecommendationsAsync()
    {
        await FakeNetwork();
        return cafes.SelectMany(c => c.Menu)
                    .OrderByDescending(d => d.Rating)
                    .ThenByDescending(d => d.ReviewCount)
                    .Take(6)
                    .ToList();
    }

    public async Task<UserProfile> GetMyProfileAsync(string? username, string? email = null)
    {
        await FakeNetwork();
        var profile = new UserProfile
        {
            Username = myUsername ?? (string.IsNullOrWhiteSpace(username) ? "Username" : username),
            Bio = myBio,
            Email = myEmail ?? email ?? "youremail@gmail.com",
            StreakDays = 1,
            Reviews = myReviews.OrderByDescending(r => r.Date).ToList()
        };

        // Photos come from the real API so they survive reloads.
        try
        {
            var me = await _http.GetFromJsonAsync<MePhotos>("api/users/me");
            if (me is not null)
            {
                profile.AvatarUrl = me.AvatarUrl;
                profile.CoverUrl = me.CoverUrl;
            }
        }
        catch (HttpRequestException) { /* not signed in / API down: show no photos */ }

        return profile;
    }

    private sealed record MePhotos(string? AvatarUrl, string? CoverUrl);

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

    // ---------- Edit Profile (sample: kept in memory until the page reloads) ----------
    // Each returns null on success, or an error message.

    public async Task<string?> UpdateProfileAsync(EditProfileForm form)
    {
        await FakeNetwork();
        myUsername = form.Username.Trim();
        myBio = form.Bio?.Trim() ?? "";
        return null;
    }

    // Photos are passed as data URLs for now. TODO (backend): upload the file and store its URL.
    public async Task<string?> UpdateAvatarAsync(string? photoUrl, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync("api/users/me/avatar", new { Url = photoUrl }, ct);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadFromJsonAsync<ApiError>(cancellationToken: ct);
            return err?.Message ?? "Failed to update avatar.";
        }
        return null;
    }

    public async Task<string?> UpdateCoverAsync(string? photoUrl, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync("api/users/me/cover", new { Url = photoUrl }, ct);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadFromJsonAsync<ApiError>(cancellationToken: ct);
            return err?.Message ?? "Failed to update cover photo.";
        }
        return null;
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
        await FakeNetwork();
        var email = form.Email.Trim();
        if (string.Equals(email, currentEmail, StringComparison.OrdinalIgnoreCase))
            return "That is already your email address.";
        myEmail = email;
        return null;
    }

    public async Task<string?> ChangePasswordAsync(ChangePasswordForm form)
    {
        await FakeNetwork();
        // Same fake password as AuthService, so you can test the error message.
        if (form.CurrentPassword != "password123") return "Your current password is incorrect.";
        return null;
    }

    // Returns null on success, or an error message (same pattern as AuthService).
    public async Task<string?> SubmitCafeReviewAsync(CafeReviewForm form)
    {
        await FakeNetwork();
        var cafe = cafes.FirstOrDefault(c => c.DisplayName == form.CafeName);
        if (cafe is null) return "Choose a cafe from the suggestions list.";

        myReviews.Add(new ReviewSummary
        {
            Id = nextReviewId++,
            Kind = ReviewKind.Cafe,
            Title = cafe.DisplayName,
            Author = "You",
            Text = form.Comment.Trim(),
            Rating = form.Rating,
            Date = DateTime.Now
        });
        return null;
    }

    public async Task<string?> SubmitDrinkReviewAsync(DrinkReviewForm form)
    {
        await FakeNetwork();
        var cafe = cafes.FirstOrDefault(c => c.DisplayName == form.CafeName);
        var drink = cafe?.Menu.FirstOrDefault(d => d.Id == form.DrinkId);
        if (cafe is null || drink is null) return "Choose a cafe and a drink from the lists.";

        myReviews.Add(new ReviewSummary
        {
            Id = nextReviewId++,
            Kind = ReviewKind.Drink,
            Title = $"{drink.Name} - {cafe.Name}",
            Author = "You",
            Text = form.Comment.Trim(),
            Rating = form.Rating,
            Date = DateTime.Now
        });
        return null;
    }

    // ---------------- sample data ----------------

    private static List<CafeInfo> BuildCafes()
    {
        var list = new List<CafeInfo>
        {
            new()
            {
                Id = 1, Name = "Starbucks", Branch = "Gateway Center",
                Address = "UG/F, Gateway Center, Araneta Center, Cubao, Quezon City",
                Rating = 4.9, ReviewCount = 13, PriceRange = "₱₱-₱₱₱", PriceLevel = 2, DistanceKm = 0.3,
                OpenUntil = "9:00 PM", Hours = "10:00 AM - 9:00 PM", Website = "https://www.starbucks.ph",
                Amenities = { "Free WiFi", "Cash/Cashless Payment", "Power Outlets", "Work/Study" },
                Quotes = "Start your day with a grande adventure and a cup of Starbucks.",
                TopReviews =
                {
                    new() { Author = "mikhaiahluver", Rating = 5, Date = new DateTime(2026, 10, 27), Text = "My go-to spot after class. The staff remember my order, the seats by the window are perfect for people-watching, and the iced coffee mallows never miss. It gets busy on weekends, so come early if you want a table near an outlet." },
                    new() { Author = "kapeqc", Rating = 5, Date = new DateTime(2026, 11, 3), Text = "Clean, bright and quiet in the mornings. Good place to study." },
                    new() { Author = "bean.there", Rating = 4, Date = new DateTime(2026, 11, 20), Text = "Drinks are consistent. A bit pricey, but the space makes up for it." }
                },
                Menu =
                {
                    new() { Id = 1, Name = "Iced Coffee Mallows", PriceRange = "₱₱-₱₱₱", Rating = 4.9, ReviewCount = 13 },
                    new() { Id = 2, Name = "Lemon Iced Tea", PriceRange = "₱₱", Rating = 4.6, ReviewCount = 9 },
                    new() { Id = 3, Name = "Chocolate Signature", PriceRange = "₱₱-₱₱₱", Rating = 4.7, ReviewCount = 11 }
                }
            },
            new()
            {
                Id = 2, Name = "BULAN Kitchen and Cafe", Branch = "Tomas Morato",
                Address = "Tomas Morato Ave., Quezon City",
                Rating = 4.7, ReviewCount = 8, PriceRange = "₱₱", PriceLevel = 2, DistanceKm = 2.1,
                OpenUntil = "11:00 PM", Hours = "11:00 AM - 11:00 PM",
                Amenities = { "Aesthetic", "Free WiFi", "Pet Friendly" },
                Quotes = "The cafe is cute and aesthetic for its moon-themed decor!",
                TopReviews =
                {
                    new() { Author = "lunatic", Rating = 5, Date = new DateTime(2026, 11, 18), Text = "The moon-themed decor is so cute and the lighting is perfect for photos." }
                },
                Menu =
                {
                    new() { Id = 4, Name = "Nebula White Chocolate Latte", PriceRange = "₱₱", Rating = 4.5, ReviewCount = 6 },
                    new() { Id = 5, Name = "Biscoff Latte", PriceRange = "₱₱", Rating = 4.1, ReviewCount = 5 },
                    new() { Id = 6, Name = "Moon Matcha", PriceRange = "₱₱", Rating = 4.4, ReviewCount = 4 }
                }
            },
            new()
            {
                Id = 3, Name = "Kapihan sa Kanto", Branch = "Maginhawa",
                Address = "Maginhawa St., Teachers Village, Quezon City",
                Rating = 4.5, ReviewCount = 21, PriceRange = "₱", PriceLevel = 1, DistanceKm = 1.4,
                OpenUntil = "12:00 AM", Hours = "8:00 AM - 12:00 AM",
                Amenities = { "Budget Friendly", "Open Until Midnight", "Power Outlets" },
                Quotes = "Best study spot near campus.",
                TopReviews =
                {
                    new() { Author = "aral.muna", Rating = 5, Date = new DateTime(2026, 12, 2), Text = "Open late, lots of outlets and the barako is strong. Perfect for cramming." }
                },
                Menu =
                {
                    new() { Id = 7, Name = "Kapeng Barako", PriceRange = "₱", Rating = 4.6, ReviewCount = 12 },
                    new() { Id = 8, Name = "Spanish Latte", PriceRange = "₱", Rating = 4.5, ReviewCount = 10 },
                    new() { Id = 9, Name = "Ube Latte", PriceRange = "₱", Rating = 4.3, ReviewCount = 7 }
                }
            },
            new()
            {
                Id = 4, Name = "Tahanan Roastery", Branch = "Poblacion",
                Address = "Poblacion, Makati City",
                Rating = 4.6, ReviewCount = 17, PriceRange = "₱₱₱", PriceLevel = 3, DistanceKm = 8.5,
                OpenUntil = "10:00 PM", Hours = "9:00 AM - 10:00 PM",
                Amenities = { "Quiet", "Aesthetic", "Cashless Payment" },
                Quotes = "Best cafe mocha in history",
                TopReviews =
                {
                    new() { Author = "flatwhitefan", Rating = 5, Date = new DateTime(2026, 11, 29), Text = "They roast their own beans and you can taste it. Worth the trip to Makati." }
                },
                Menu =
                {
                    new() { Id = 10, Name = "Cafe Mocha", PriceRange = "₱₱₱", Rating = 4.8, ReviewCount = 9 },
                    new() { Id = 11, Name = "Flat White", PriceRange = "₱₱₱", Rating = 4.6, ReviewCount = 8 },
                    new() { Id = 12, Name = "Cold Brew", PriceRange = "₱₱", Rating = 4.4, ReviewCount = 6 }
                }
            }
        };

        // Fill in the cafe details on each drink (the API would send these already filled).
        foreach (var cafe in list)
        {
            foreach (var drink in cafe.Menu)
            {
                drink.CafeId = cafe.Id;
                drink.CafeName = cafe.DisplayName;
                drink.CafeAddress = cafe.Address;
            }
        }
        return list;
    }

    private static List<ReviewSummary> BuildMyReviews() => new()
    {
        new() { Id = 1, Kind = ReviewKind.Cafe, Title = "BULAN Kitchen and Cafe - Tomas Morato", Author = "You", Rating = 5, Date = new DateTime(2026, 11, 18, 18, 0, 0), Text = "The cafe is cute and aesthetic for its moon-themed decor!" },
        new() { Id = 2, Kind = ReviewKind.Drink, Title = "Nebula White Chocolate Latte - BULAN Kitchen and Cafe", Author = "You", Rating = 4, Date = new DateTime(2026, 11, 18, 17, 0, 0), Text = "The coffee is strong. The presentation is nice since you can eat the cookie on top." },
        new() { Id = 3, Kind = ReviewKind.Drink, Title = "Biscoff Latte - BULAN Kitchen and Cafe", Author = "You", Rating = 3, Date = new DateTime(2026, 11, 18, 16, 0, 0), Text = "The drink is a little pricey for the taste." }
    };
}
