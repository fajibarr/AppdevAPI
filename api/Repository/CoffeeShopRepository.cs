using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class CoffeeShopRepository : ICoffeeShopRepository
    {
        private readonly ApplicationDBContext _context;

        public CoffeeShopRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<CoffeeShop>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.CoffeeShops
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<CoffeeShop?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.CoffeeShops
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        public async Task<List<string>> GetTopAmenityNamesAsync(int cafeId, int take, CancellationToken ct = default)
        {
            return await _context.ShopAmenities
                .AsNoTracking()
                .Where(a => a.Review.CoffeeShopId == cafeId)
                .GroupBy(a => a.Amenity.Name)
                .OrderByDescending(g => g.Count()).ThenBy(g => g.Key)
                .Select(g => g.Key)
                .Take(take)
                .ToListAsync(ct);
        }

        public async Task<List<string>> GetPhotoUrlsAsync(int cafeId, CancellationToken ct = default)
        {
            return await _context.CafePhotos
                .AsNoTracking()
                .Where(p => p.CoffeeShopId == cafeId)
                .OrderBy(p => p.SortOrder).ThenBy(p => p.Id)
                .Select(p => p.Url)
                .ToListAsync(ct);
        }

        public async Task<List<ShopReview>> GetTopReviewsAsync(int cafeId, int take, CancellationToken ct = default)
        {
            return await _context.ShopReviews
                .AsNoTracking()
                .Include(r => r.CofeeShop)
                .Include(r => r.User)
                .Where(r => r.CoffeeShopId == cafeId)
                .OrderByDescending(r => r.Rating).ThenByDescending(r => r.DateWritten)
                .Take(take)
                .ToListAsync(ct);
        }
    }
}
