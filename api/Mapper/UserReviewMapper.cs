using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using api.Dtos.User;
using api.Models;
using api.Dtos.UserReview;

namespace api.Mapper
{
    public static class UserReviewMapper
    {
        public static UserReviewDto ToUserReviewDto(this UserReview userReviewModel)
        {
            return new UserReviewDto
            {
                Id = userReviewModel.Id,
                Title = userReviewModel.Title,
                Review = userReviewModel.Review,
                DateWritten = userReviewModel.DateWritten,
                Rating = userReviewModel.Rating,
                FilePath = userReviewModel.FilePath,
                FoodItemId = userReviewModel.FoodItemId,
                UserId = userReviewModel.UserId
            };
        }
    }
}