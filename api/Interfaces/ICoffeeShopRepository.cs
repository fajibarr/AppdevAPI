using api.Models;

namespace api.Interfaces
{
    public interface ICoffeeShopRepository
    {
        Task<List<CoffeeShop>> GetAllAsync();
    }
}