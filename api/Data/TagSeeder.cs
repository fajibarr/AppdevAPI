using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public static class TagSeeder
{
    private static readonly string[] VibeNames = { "Quiet", "Cozy", "Aesthetic", "Lively", "Work/Study", "Chill" };
    private static readonly string[] AmenityNames = { "Free WiFi", "Power Outlets", "Pet Friendly", "Budget Friendly", "Open Until Midnight", "Cashless Payment" };
    private static readonly string[] TasteNames = { "Sweet", "Creamy", "Nutty", "Bold", "Fruity", "Bitter", "Bland" };

    public static async Task SeedTagsAsync(this ApplicationDBContext db)
    {
        await AddMissingAsync(db.Vibes, VibeNames, v => v.Name, n => new Vibe { Name = n });
        await AddMissingAsync(db.Amenities, AmenityNames, a => a.Name, n => new Amenity { Name = n });
        await AddMissingAsync(db.Tastes, TasteNames, t => t.Name, n => new Taste { Name = n });
        await db.SaveChangesAsync();
    }

    private static async Task AddMissingAsync<T>(
        DbSet<T> set, string[] names, Func<T, string> getName, Func<string, T> create) where T : class
    {
        var existing = (await set.ToListAsync())
            .Select(getName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var name in names.Where(n => !existing.Contains(n)))
            set.Add(create(name));
    }
}
