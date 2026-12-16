using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class DrinkReview
    {
        public int Id { get; set; } 

        [Required]
        [StringLength(500)]
        public string Review { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string ServingMethod { get; set; } = string.Empty;

        [Required]
        public int Rating { get; set; }

        public DateTime DateWritten { get; set; } = DateTime.Now;

        public string FilePath { get; set; } = string.Empty;


        public List<DrinkTaste> DrinkTastes { get; set; } = new(); // Link to Drink to Taste Join Table

        public int? FoodItemId { get; set; } = null!; // FK of Food Item

        public FoodItem? FoodItem { get; set; } // Navigation prop to Food Item

        public int? UserId { get; set; } = null!; // FK of User

        public User? User { get; set; } // Navigation prop to User

        public int? CoffeeShopId { get; set; } = null!; // FK of CoffeeShop
        
        public CoffeeShop? CofeeShop { get; set; } // Navigation prop to CoffeeShop
    }
}