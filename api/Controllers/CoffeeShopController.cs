using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using api.Data;
using Microsoft.EntityFrameworkCore;
using api.Interfaces;
using api.Mapper;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoffeeShopController : ControllerBase
    {
        private readonly ICoffeeShopRepository _cafeRepo;

        public CoffeeShopController(ICoffeeShopRepository cafeRepo)
        {
            _cafeRepo = cafeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cafes = await _cafeRepo.GetAllAsync();
            var dtos = cafes.Select(c => c.ToCafeSummaryDto()).ToList();
            return Ok(dtos);
        }
    }
}
