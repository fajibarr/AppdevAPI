using System.ComponentModel.DataAnnotations;

namespace api.Dtos;

public enum ReviewKind
{
    Cafe,
    Drink
}

public abstract class CreateReviewDto
{
    // The id of the CoffeeShop (the client's CafeSummary.Id).
    [Range(1, int.MaxValue, ErrorMessage = "Choose a cafe from the suggestions.")]
    public int CafeId { get; set; }

    [Range(1, 5, ErrorMessage = "Give a star rating.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Write a short comment.")]
    [StringLength(500, ErrorMessage = "Keep it under 500 characters.")]
    public string Comment { get; set; } = string.Empty;

    [MaxLength(10, ErrorMessage = "You can attach up to 10 photos.")]
    public List<string> PhotoNames { get; set; } = new();
}

public class CreateCafeReviewDto : CreateReviewDto
{
    [MaxLength(20)] public List<string> Vibes { get; set; } = new();
    [MaxLength(20)] public List<string> Amenities { get; set; } = new();
}


public class CreateDrinkReviewDto : CreateReviewDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a drink from the menu.")]
    public int DrinkId { get; set; }

    [Required(ErrorMessage = "Choose Hot or Iced.")]
    [RegularExpression("^(Hot|Iced)$", ErrorMessage = "Served must be Hot or Iced.")]
    public string Served { get; set; } = string.Empty;

    [MaxLength(20)] public List<string> Tastes { get; set; } = new();
}

public class ReviewSummaryDto
{
    public int Id { get; set; }
    public ReviewKind Kind { get; set; }
    public string Title { get; set; } = string.Empty;   
    public string Author { get; set; } = string.Empty;  
    public string Text { get; set; } = string.Empty;    
    public int Rating { get; set; }
    public DateTime Date { get; set; }                  
}
