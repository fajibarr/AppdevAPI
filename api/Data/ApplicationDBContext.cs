using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            
        }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<UserReview> UserReviews { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CoffeeShop> CoffeeShops { get; set; }

        // DB population with dummy data
        /*
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserReview>().HasData(
                new UserReview 
                { 
                    Id = 1, 
                    DateWritten = new DateTime(2026, 5, 26),
                    FilePath = "",
                    FoodItemId = 1,
                    Rating = 5,
                    Review = "Balikan ko to uli.", 
                    Title = "Masarap tong kape na to!", 
                    UserId = 8
                }
            ); 
        } */
    }
}