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
    [Route("api/review")]
    [ApiController]
    public class UserReviewController : ControllerBase
    {
        private readonly IUserReviewRepository _userReviewRepo;
        
        public UserReviewController(IUserReviewRepository userReviewRepo)
        {
            _userReviewRepo = userReviewRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var reviews = await _userReviewRepo.GetAllAsync();
            var userReviewDto = reviews.Select(s=> s.ToUserReviewDto());
            return Ok(reviews);
        }
    }
}