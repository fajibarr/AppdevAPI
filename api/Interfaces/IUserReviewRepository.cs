using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using api.Models;
using api.Dtos.User;
using Microsoft.EntityFrameworkCore;

namespace api.Interfaces
{
    public interface IUserReviewRepository
    {
        Task<List<UserReview>> GetAllAsync();  
    }
}