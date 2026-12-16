using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace api.Models
{
    public class Amenity
    {
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
    }
}