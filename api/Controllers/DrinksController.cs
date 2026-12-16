using api.Dtos;
using api.Interfaces;
using api.Mapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/drinks")]
public class DrinksController : ControllerBase
{
    private readonly IFoodItemRepository _foods;

    public DrinksController(IFoodItemRepository foods) => _foods = foods;

    [HttpGet("recommendations")]
    public async Task<ActionResult<List<DrinkItemDto>>> GetRecommendations(CancellationToken ct)
    {
        var top = await _foods.GetTopRatedAsync(6, ct);
        return top.Select(t => t.ToDto()).ToList();
    }
}