using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace api.Dtos.UserReview
{
    public class UserReviewDto
    {
        public int Id { get; set; } 
        public string Review { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime DateWritten { get; set; } = DateTime.Now;
        public int Rating { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public int? FoodItemId { get; set; } // FK of Food Item
        public int? UserId { get; set; } // FK of User
    }
}