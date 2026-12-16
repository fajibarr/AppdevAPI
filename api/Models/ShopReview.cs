using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class ShopReview
    {
        public int Id { get; set; } 

        [Required]
        [StringLength(500)]
        public string Review { get; set; } = string.Empty;

        [Required]
        public int Rating { get; set; }

        public DateTime DateWritten { get; set; } = DateTime.Now;

        public string FilePath { get; set; } = string.Empty;

        public List<ShopAmenity> ShopAmenities { get; set; } = new(); // Link to Shop to Amenity Join Table

        public List<ShopVibe> ShopVibes { get; set; } = new(); // Link to Shop to Vibe Join Table

        public int? UserId { get; set; } = null!; // FK of User

        public User? User { get; set; } // Navigation prop to User

        public int? CoffeeShopId { get; set; } = null!; // FK of CoffeeShop
        
        public CoffeeShop? CofeeShop { get; set; } // Navigation prop to CoffeeShop
    }
}