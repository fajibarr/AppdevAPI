namespace api.Dtos;

public class CafeSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Branch { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string PriceRange { get; set; } = string.Empty;   // e.g. "₱₱-₱₱₱"
    public int PriceLevel { get; set; }                       // 1 = cheap, 3 = pricey
    public double DistanceKm { get; set; }
    public string? ImageUrl { get; set; }
    public string? Quotes { get; set; }
}

public class CafeInfoDto : CafeSummaryDto
{
    public string OpenUntil { get; set; } = string.Empty;
    public string Hours { get; set; } = string.Empty;
    public string? Website { get; set; }
    public List<string> Amenities { get; set; } = new();
    public List<string> PhotoUrls { get; set; } = new();
    public List<ReviewSummaryDto> TopReviews { get; set; } = new();
    public List<DrinkItemDto> Menu { get; set; } = new();
}

public class DrinkItemDto
{
    public int Id { get; set; }
    public int CafeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CafeName { get; set; } = string.Empty;
    public string CafeAddress { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string? ImageUrl { get; set; }
}
