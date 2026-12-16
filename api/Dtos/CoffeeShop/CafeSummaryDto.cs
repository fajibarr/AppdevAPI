using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.CoffeeShop
{
    public class CafeSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
        public decimal PriceLevel { get; set; }
        public decimal DistanceKm { get; set; }
        public decimal OverallRating { get; set; }
        public string? PriceRange { get; set; }
        public string? DisplayName { get; set; }
        public string? ImageUrl { get; set; }
        public string? Quote { get; set; }
        public List<string> Lines { get; set; } = new();
    }
}