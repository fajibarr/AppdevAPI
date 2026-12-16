using Microsoft.EntityFrameworkCore;

namespace api.Data;

public static class RatingUpdater
{
    public static async Task RecalculateShopRatingAsync(
        this ApplicationDBContext db, int shopId, CancellationToken ct = default)
    {
        var shop = await db.CoffeeShops.FindAsync(new object[] { shopId }, ct);
        if (shop is null) return;

        var reviews = db.ShopReviews.Where(r => r.CoffeeShopId == shopId);
        var count = await reviews.CountAsync(ct);

        shop.ReviewCount = count;
        shop.OverallRating = count == 0 ? 0 : Math.Round((decimal)await reviews.AverageAsync(r => r.Rating, ct), 2);
        await db.SaveChangesAsync(ct);
    }

    public static async Task RecalculateDrinkRatingAsync(
        this ApplicationDBContext db, int foodItemId, CancellationToken ct = default)
    {
        var item = await db.FoodItems.FindAsync(new object[] { foodItemId }, ct);
        if (item is null) return;

        var reviews = db.DrinkReviews.Where(r => r.FoodItemId == foodItemId);
        var count = await reviews.CountAsync(ct);

        item.OverallRating = count == 0 ? 0 : Math.Round((decimal)await reviews.AverageAsync(r => r.Rating, ct), 2);
        await db.SaveChangesAsync(ct);
    }
}
