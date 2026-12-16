using System.Globalization;
using api.Dtos;
using api.Interfaces;
using api.Models;

namespace api.Mapper;

public static class CafeMapper
{

    private const decimal CheapMax = 150m;
    private const decimal MidMax = 250m;

    public static int PriceLevel(decimal price) => price <= CheapMax ? 1 : price <= MidMax ? 2 : 3;

    public static string StaticPrice(decimal price) => $"₱{price:N2}"; 

    private static string Pesos(int level) => new('₱', level);

    public static string PriceRange(decimal low, decimal high)
    {
        var a = PriceLevel(Math.Min(low, high));
        var b = PriceLevel(Math.Max(low, high));
        return a == b ? Pesos(a) : $"{Pesos(a)}-{Pesos(b)}";
    }

    public static CafeSummaryDto ToSummary(this CoffeeShop shop)
    {
        var dto = new CafeSummaryDto();
        Fill(dto, shop);
        return dto;
    }

    public static CafeInfoDto ToInfo(
        this CoffeeShop shop,
        List<string> amenities,
        List<string> galleryUrls,
        List<ReviewSummaryDto> topReviews,
        List<DrinkItemDto> menu)
    {

        var photos = galleryUrls.Count > 0 ? galleryUrls
            : string.IsNullOrWhiteSpace(shop.ImageUrl) ? new List<string>()
            : new List<string> { shop.ImageUrl };

        var dto = new CafeInfoDto
        {
            OpenUntil = FormatTime(shop.ClosingHour),
            Hours = $"{FormatTime(shop.OpeningHour)} - {FormatTime(shop.ClosingHour)}",
            Amenities = amenities,
            PhotoUrls = photos,
            TopReviews = topReviews,
            Menu = menu
        };
        Fill(dto, shop);
        return dto;
    }

    public static DrinkItemDto ToDto(this FoodItemListing row) =>
        row.Item.ToDto(row.Shop, row.ReviewCount);

    public static DrinkItemDto ToDto(this FoodItem item, CoffeeShop shop, int reviewCount) => new()
    {
        Id = item.Id,
        CafeId = shop.Id,
        Name = item.Name,
        CafeName = shop.ToDisplayName(),
        CafeAddress = shop.Address,
        Price = StaticPrice(item.Price),
        Rating = (double)item.OverallRating,
        ReviewCount = reviewCount,
        ImageUrl = item.ImageUrl      
    };

    private static void Fill(CafeSummaryDto dto, CoffeeShop shop)
    {
        dto.Id = shop.Id;
        dto.Name = shop.Name;
        dto.Branch = shop.Branch;
        dto.Address = shop.Address;
        dto.Rating = (double)shop.OverallRating;
        dto.ReviewCount = shop.ReviewCount;
        dto.PriceRange = PriceRange(shop.FloorPrice, shop.CeilingPrice);
        dto.PriceLevel = PriceLevel((shop.FloorPrice + shop.CeilingPrice) / 2);
        dto.DistanceKm = (double)shop.DistanceKm;
        dto.ImageUrl = shop.ImageUrl;    
        dto.Quotes = shop.Quotes;
    }

    private static string FormatTime(TimeOnly time) => time.ToString("h:mm tt", CultureInfo.InvariantCulture);
}