using api.Data;
using api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class FoodItemRepository : IFoodItemRepository
{
    private readonly ApplicationDBContext _db;

    public FoodItemRepository(ApplicationDBContext db) => _db = db;

    public async Task<List<FoodItemListing>> GetMenuAsync(int cafeId, CancellationToken ct = default)
    {
        var rows = await _db.FoodItems
            .AsNoTracking()
            .Where(f => f.CoffeeShopId == cafeId)
            .OrderBy(f => f.Id)
            .Select(f => new { Item = f, Shop = f.CoffeeShop!, Reviews = f.UserReviews.Count })
            .ToListAsync(ct);

        return rows.Select(x => new FoodItemListing(x.Item, x.Shop, x.Reviews)).ToList();
    }

    public async Task<List<FoodItemListing>> GetTopRatedAsync(int take, CancellationToken ct = default)
    {
        var rows = await _db.FoodItems
            .AsNoTracking()
            .Where(f => f.CoffeeShop != null)
            .Select(f => new { Item = f, Shop = f.CoffeeShop!, Reviews = f.UserReviews.Count })
            .OrderByDescending(x => x.Item.OverallRating).ThenByDescending(x => x.Reviews)
            .Take(take)
            .ToListAsync(ct);

        return rows.Select(x => new FoodItemListing(x.Item, x.Shop, x.Reviews)).ToList();
    }
}
