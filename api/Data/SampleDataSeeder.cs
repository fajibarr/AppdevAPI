using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public static class SampleDataSeeder
{
    public static async Task SeedSampleCafesAsync(this ApplicationDBContext db)
    {
        if (await db.CoffeeShops.AnyAsync()) return;

        db.CoffeeShops.AddRange(
            Shop("Starbucks", "Gateway Center",
                "UG/F, Gateway Center, Araneta Center, Cubao, Quezon City",
                floor: 180, ceiling: 280, open: new(10, 0), close: new(21, 0), km: 0.3m,
                quote: "Start your day with a grande adventure and a cup of Starbucks.",
                ("Iced Coffee Mallows", 230), ("Lemon Iced Tea", 160), ("Chocolate Signature", 240)),

            Shop("BULAN Kitchen and Cafe", "Tomas Morato",
                "Tomas Morato Ave., Quezon City",
                floor: 160, ceiling: 220, open: new(11, 0), close: new(23, 0), km: 2.1m,
                quote: "The cafe is cute and aesthetic for its moon-themed decor!",
                ("Nebula White Chocolate Latte", 190), ("Biscoff Latte", 200), ("Moon Matcha", 180)),

            Shop("Kapihan sa Kanto", "Maginhawa",
                "Maginhawa St., Teachers Village, Quezon City",
                floor: 80, ceiling: 130, open: new(8, 0), close: new(0, 0), km: 1.4m,
                quote: "Best study spot near campus.",
                ("Kapeng Barako", 90), ("Spanish Latte", 110), ("Ube Latte", 120)),

            Shop("Tahanan Roastery", "Poblacion",
                "Poblacion, Makati City",
                floor: 260, ceiling: 350, open: new(9, 0), close: new(22, 0), km: 8.5m,
                quote: "Best cafe mocha in history",
                ("Cafe Mocha", 280), ("Flat White", 270), ("Cold Brew", 200)));

        await db.SaveChangesAsync();
    }

    private static CoffeeShop Shop(
        string name, string branch, string address,
        decimal floor, decimal ceiling, TimeOnly open, TimeOnly close, decimal km, string quote,
        params (string Name, decimal Price)[] drinks) => new()
    {
        Name = name,
        Branch = branch,
        Address = address,
        FloorPrice = floor,
        CeilingPrice = ceiling,
        OpeningHour = open,
        ClosingHour = close,
        DistanceKm = km,
        Quotes = quote,
        FoodItems = drinks.Select(d => new FoodItem { Name = d.Name, Price = d.Price }).ToList()
    };
}
