using api.Data;
using api.Dtos;
using api.Mapper;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers;

[ApiController]
[Authorize]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly ApplicationDBContext _db;

    public ReviewsController(ApplicationDBContext db) => _db = db;

    [HttpPost("cafe")]
    public async Task<ActionResult<ReviewSummaryDto>> CreateCafeReview(
        CreateCafeReviewDto dto, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var username = await GetUsernameAsync(userId, ct);
        if (username is null) return Unauthorized();

        var shop = await _db.CoffeeShops.FindAsync(new object[] { dto.CafeId }, ct);
        if (shop is null)
        {
            ModelState.AddModelError(nameof(dto.CafeId), "That cafe doesn't exist.");
            return ValidationProblem(ModelState);
        }

        var vibeIds = MatchIds(dto.Vibes, await _db.Vibes.AsNoTracking().ToListAsync(ct),
            v => v.Id, v => v.Name, nameof(dto.Vibes), ModelState);
        var amenityIds = MatchIds(dto.Amenities, await _db.Amenities.AsNoTracking().ToListAsync(ct),
            a => a.Id, a => a.Name, nameof(dto.Amenities), ModelState);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var review = dto.ToEntity(userId, vibeIds, amenityIds);
        review.CofeeShop = shop;

        // Save the review and refresh the cafe's average rating together.
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        _db.ShopReviews.Add(review);
        await _db.SaveChangesAsync(ct);
        await _db.RecalculateShopRatingAsync(shop.Id, ct);
        await tx.CommitAsync(ct);

        return Ok(review.ToSummary(username));
    }

    [HttpPost("drink")]
    public async Task<ActionResult<ReviewSummaryDto>> CreateDrinkReview(
        CreateDrinkReviewDto dto, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var username = await GetUsernameAsync(userId, ct);
        if (username is null) return Unauthorized();

        var shop = await _db.CoffeeShops.FindAsync(new object[] { dto.CafeId }, ct);
        if (shop is null)
        {
            ModelState.AddModelError(nameof(dto.CafeId), "That cafe doesn't exist.");
            return ValidationProblem(ModelState);
        }

        var drink = await _db.FoodItems.FirstOrDefaultAsync(
            f => f.Id == dto.DrinkId && f.CoffeeShopId == dto.CafeId, ct);
        if (drink is null)
        {
            ModelState.AddModelError(nameof(dto.DrinkId), "That drink isn't on this cafe's menu.");
            return ValidationProblem(ModelState);
        }

        var tasteIds = MatchIds(dto.Tastes, await _db.Tastes.AsNoTracking().ToListAsync(ct),
            t => t.Id, t => t.Name, nameof(dto.Tastes), ModelState);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var review = dto.ToEntity(userId, tasteIds);
        review.CofeeShop = shop;
        review.FoodItem = drink;

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        _db.DrinkReviews.Add(review);
        await _db.SaveChangesAsync(ct);
        await _db.RecalculateDrinkRatingAsync(drink.Id, ct);
        await tx.CommitAsync(ct);

        return Ok(review.ToSummary(username));
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<ReviewSummaryDto>>> GetMine(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var username = await GetUsernameAsync(userId, ct);
        if (username is null) return Unauthorized();

        var shopReviews = await _db.ShopReviews
            .AsNoTracking()
            .Include(r => r.CofeeShop)
            .Where(r => r.UserId == userId)
            .ToListAsync(ct);

        var drinkReviews = await _db.DrinkReviews
            .AsNoTracking()
            .Include(r => r.CofeeShop)
            .Include(r => r.FoodItem)
            .Where(r => r.UserId == userId)
            .ToListAsync(ct);

        return shopReviews.Select(r => r.ToSummary(username))
            .Concat(drinkReviews.Select(r => r.ToSummary(username)))
            .OrderByDescending(r => r.Date)
            .ToList();
    }

    private bool TryGetUserId(out Guid userId) =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    private Task<string?> GetUsernameAsync(Guid userId, CancellationToken ct) =>
        _db.Users.Where(u => u.Id == userId).Select(u => u.Username).FirstOrDefaultAsync(ct);

    private static List<int> MatchIds<T>(
        IEnumerable<string> requested, List<T> all,
        Func<T, int> getId, Func<T, string> getName,
        string field, ModelStateDictionary modelState)
    {
        var ids = new List<int>();
        foreach (var name in requested.Select(n => n.Trim()).Where(n => n.Length > 0))
        {
            var match = all.FirstOrDefault(t => string.Equals(getName(t), name, StringComparison.OrdinalIgnoreCase));
            if (match is null) modelState.AddModelError(field, $"\"{name}\" isn't a valid option.");
            else ids.Add(getId(match));
        }
        return ids.Distinct().ToList();
    }
}
