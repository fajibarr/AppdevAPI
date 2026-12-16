using api.Models;

namespace api.Interfaces
{
    public interface ICoffeeShopRepository
    {
        Task<List<CoffeeShop>> GetAllAsync(CancellationToken ct = default);

        Task<CoffeeShop?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<List<string>> GetTopAmenityNamesAsync(int cafeId, int take, CancellationToken ct = default);

        Task<List<string>> GetPhotoUrlsAsync(int cafeId, CancellationToken ct = default);

        Task<List<ShopReview>> GetTopReviewsAsync(int cafeId, int take, CancellationToken ct = default);
    }
}
