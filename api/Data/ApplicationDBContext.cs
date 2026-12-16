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
        public DbSet<DrinkReview> DrinkReviews { get; set; }
        public DbSet<ShopReview> ShopReviews { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CoffeeShop> CoffeeShops { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<DrinkTaste> DrinkTastes { get; set; }
        public DbSet<ShopAmenity> ShopAmenities { get; set; }
        public DbSet<ShopVibe> ShopVibes  { get; set; }
        public DbSet<Taste> Tastes { get; set; }
        public DbSet<Vibe> Vibes { get; set; }
        public DbSet<CafePhoto> CafePhotos { get; set; }
    }
}