using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace api.Models
{
    public class ShopVibe
    {
        public int Id { get; set; }

        public ShopReview Review { get; set; } = null!;

        public int VibeId { get; set; }
        
        public Vibe Vibe { get; set; } = null!;
    }
}