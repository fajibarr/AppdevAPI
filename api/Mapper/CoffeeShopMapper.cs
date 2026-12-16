using api.Dtos.CoffeeShop;
using api.Models;

namespace api.Mapper
{
    public static class CafeMapper
    {
        public static CafeSummaryDto ToCafeSummaryDto(this CoffeeShop cafe)
        {
            return new CafeSummaryDto
            {
                Id = cafe.Id,
                Name = cafe.Name,
                Branch = cafe.Branch,
                Address = cafe.Address,
                Rating = cafe.OverallRating,
                ReviewCount = cafe.ReviewCount,
                PriceRange = $"{cafe.FloorPrice} + - + {cafe.CeilingPrice}",
                PriceLevel = cafe.CeilingPrice - cafe.FloorPrice,
                DisplayName = cafe.Name,
                DistanceKm = cafe.DistanceKm,
                ImageUrl = cafe.ImageUrl,
                Quote = cafe.Quotes
            };
        }
    }
}