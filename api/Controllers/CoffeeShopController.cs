using api.Dtos;
using api.Interfaces;
using api.Mapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/cafes")]
public class CoffeeShopController : ControllerBase
{
    private readonly ICoffeeShopRepository _cafes;
    private readonly IFoodItemRepository _foods;

    public CoffeeShopController(ICoffeeShopRepository cafes, IFoodItemRepository foods)
    {
        _cafes = cafes;
        _foods = foods;
    }

    [HttpGet]
    public async Task<ActionResult<List<CafeSummaryDto>>> GetAll(CancellationToken ct)
    {
        var shops = await _cafes.GetAllAsync(ct);
        return shops.Select(s => s.ToSummary()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CafeInfoDto>> GetById(int id, CancellationToken ct)
    {
        var shop = await _cafes.GetByIdAsync(id, ct);
        if (shop is null) return NotFound();

        var amenities = await _cafes.GetTopAmenityNamesAsync(id, 6, ct);
        var photos = await _cafes.GetPhotoUrlsAsync(id, ct);
        var reviews = await _cafes.GetTopReviewsAsync(id, 3, ct);
        var menu = await _foods.GetMenuAsync(id, ct);

        return shop.ToInfo(
            amenities,
            photos,
            reviews.Select(r => r.ToSummary(r.User?.Username ?? "")).ToList(),
            menu.Select(m => m.ToDto()).ToList());
    }

    [HttpGet("{id:int}/menu")]
    public async Task<ActionResult<List<DrinkItemDto>>> GetMenu(int id, CancellationToken ct)
    {
        var menu = await _foods.GetMenuAsync(id, ct);
        return menu.Select(m => m.ToDto()).ToList();
    }
}