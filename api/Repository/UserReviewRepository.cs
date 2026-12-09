using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using api.Interfaces;
using api.Models;
using api.Data;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;
using api.Dtos.User;

namespace api.Repository
{
    public class UserReviewRepository : IUserReviewRepository
    {
        private readonly ApplicationDBContext _context;
        public UserReviewRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<UserReview>> GetAllAsync()
        {
            return await _context.UserReviews.ToListAsync();
        }
    }
}