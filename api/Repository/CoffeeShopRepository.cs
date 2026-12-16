using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class CoffeeShopRepository : ICoffeeShopRepository
    {
        private readonly ApplicationDBContext _context;

        public CoffeeShopRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<CoffeeShop>> GetAllAsync()
        {
            return await _context.CoffeeShops
                .AsNoTracking()
                .ToListAsync();
        }
    }
}