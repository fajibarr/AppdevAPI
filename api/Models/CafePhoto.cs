using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class CafePhoto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public int CoffeeShopId { get; set; }          
        public CoffeeShop CoffeeShop { get; set; } = null!;
    }
}
