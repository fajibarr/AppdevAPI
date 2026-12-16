using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace api.Models
{
    public class DrinkTaste
    {
        public int Id { get; set; }

        public DrinkReview Review { get; set; } = null!;

        public int TasteId { get; set; }
        
        public Taste Taste { get; set; } = null!;
    }
}