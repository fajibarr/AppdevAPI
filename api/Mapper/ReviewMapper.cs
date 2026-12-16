using api.Dtos;
using api.Models;

namespace api.Mapper;

public static class ReviewMapper
{
    public static ShopReview ToEntity(
        this CreateCafeReviewDto dto, Guid userId, List<int> vibeIds, List<int> amenityIds) => new()
    {
        UserId = userId,
        CoffeeShopId = dto.CafeId,
        Rating = dto.Rating,
        Review = dto.Comment.Trim(),
        FilePath = JoinPhotos(dto.PhotoNames),
        DateWritten = DateTime.UtcNow,
        ShopVibes = vibeIds.Select(id => new ShopVibe { VibeId = id }).ToList(),
        ShopAmenities = amenityIds.Select(id => new ShopAmenity { AmenityId = id }).ToList()
    };

    public static DrinkReview ToEntity(
        this CreateDrinkReviewDto dto, Guid userId, List<int> tasteIds) => new()
    {
        UserId = userId,
        CoffeeShopId = dto.CafeId,
        FoodItemId = dto.DrinkId,
        Rating = dto.Rating,
        ServingMethod = dto.Served,
        Review = dto.Comment.Trim(),
        FilePath = JoinPhotos(dto.PhotoNames),
        DateWritten = DateTime.UtcNow,
        DrinkTastes = tasteIds.Select(id => new DrinkTaste { TasteId = id }).ToList()
    };

    public static ReviewSummaryDto ToSummary(this ShopReview review, string author) => new()
    {
        Id = review.Id,
        Kind = ReviewKind.Cafe,
        Title = review.CofeeShop?.ToDisplayName() ?? "Unknown cafe",
        Author = author,
        Text = review.Review,
        Rating = review.Rating,
        Date = AsUtc(review.DateWritten)
    };

    public static ReviewSummaryDto ToSummary(this DrinkReview review, string author) => new()
    {
        Id = review.Id,
        Kind = ReviewKind.Drink,
        Title = $"{review.FoodItem?.Name ?? "Drink"} - {review.CofeeShop?.Name ?? "Unknown cafe"}",
        Author = author,
        Text = review.Review,
        Rating = review.Rating,
        Date = AsUtc(review.DateWritten)
    };

    public static string ToDisplayName(this CoffeeShop shop) =>
        string.IsNullOrWhiteSpace(shop.Branch) ? shop.Name : $"{shop.Name} - {shop.Branch}";

    private static string JoinPhotos(IEnumerable<string>? names) =>
        string.Join('|', (names ?? Enumerable.Empty<string>())
            .Select(n => n.Trim().Replace("|", ""))
            .Where(n => n.Length > 0));

    private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
