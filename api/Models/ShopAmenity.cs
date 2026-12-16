using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace api.Models
{
    public class ShopAmenity
    {
        public int Id { get; set; }

        public ShopReview Review { get; set; } = null!;

        public int AmenityId { get; set; }
        
        public Amenity Amenity { get; set; } = null!;
    }
}