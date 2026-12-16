using api.Models;

namespace api.Interfaces;
public record FoodItemListing(FoodItem Item, CoffeeShop Shop, int ReviewCount);

public interface IFoodItemRepository
{
    Task<List<FoodItemListing>> GetMenuAsync(int cafeId, CancellationToken ct = default);
    Task<List<FoodItemListing>> GetTopRatedAsync(int take, CancellationToken ct = default);
}
