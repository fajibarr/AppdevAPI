using System.ComponentModel.DataAnnotations;

namespace Client.Models;

// These classes are the shapes the pages expect to receive from the API (DTOs).
// Share them with the backend so the endpoints return JSON with the same property names.

public class CafeSummary
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Branch { get; set; } = "";
    public string Address { get; set; } = "";
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string PriceRange { get; set; } = "";   // for display, e.g. "₱₱-₱₱₱"
    public int PriceLevel { get; set; }             // 1 = cheap, 3 = pricey (used by the budget filter)
    public double DistanceKm { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Quotes { get; set; } = new();

    public string DisplayName => string.IsNullOrWhiteSpace(Branch) ? Name : $"{Name} - {Branch}";
}

// Everything the cafe page needs.
public class CafeInfo : CafeSummary
{
    public string OpenUntil { get; set; } = "";
    public string Hours { get; set; } = "";
    public string? Website { get; set; }
    public List<string> Amenities { get; set; } = new();
    public List<string> PhotoUrls { get; set; } = new();
    public List<ReviewSummary> TopReviews { get; set; } = new();
    public List<DrinkItem> Menu { get; set; } = new();
}

public class DrinkItem
{
    public int Id { get; set; }
    public int CafeId { get; set; }
    public string Name { get; set; } = "";
    public string CafeName { get; set; } = "";
    public string CafeAddress { get; set; } = "";
    public string PriceRange { get; set; } = "";
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string? ImageUrl { get; set; }
}

public enum ReviewKind { Cafe, Drink }

public class ReviewSummary
{
    public int Id { get; set; }
    public ReviewKind Kind { get; set; }
    public string Title { get; set; } = "";     // cafe name, or "Drink - Cafe"
    public string Author { get; set; } = "";
    public string Text { get; set; } = "";
    public int Rating { get; set; }
    public DateTime Date { get; set; }

    public string TypeLabel => Kind == ReviewKind.Cafe ? "Cafe Review" : "Drink or Pastry Review";
}

public class UserProfile
{
    public string Username { get; set; } = "";
    public string Bio { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public string? CoverUrl { get; set; }
    public string Email { get; set; } = "";
    public int StreakDays { get; set; }
    public List<ReviewSummary> Reviews { get; set; } = new();
}

// ---------- Form models (what the review pages send to the API) ----------

public class CafeReviewForm
{
    [Required(ErrorMessage = "Choose a cafe from the suggestions.")]
    public string CafeName { get; set; } = "";

    [Range(1, 5, ErrorMessage = "Give the cafe a star rating.")]
    public int Rating { get; set; }

    public List<string> Vibes { get; set; } = new();
    public List<string> Amenities { get; set; } = new();

    [Required(ErrorMessage = "Write a short comment.")]
    [StringLength(500, ErrorMessage = "Keep it under 500 characters.")]
    public string Comment { get; set; } = "";

    public List<string> PhotoNames { get; set; } = new();
}

public class DrinkReviewForm
{
    [Required(ErrorMessage = "Choose a cafe from the suggestions.")]
    public string CafeName { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Choose a drink from the menu.")]
    public int DrinkId { get; set; }

    [Range(1, 5, ErrorMessage = "Give the drink a star rating.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Choose Hot or Iced.")]
    public string Served { get; set; } = "";

    public List<string> Tastes { get; set; } = new();

    [Required(ErrorMessage = "Write a short comment.")]
    [StringLength(500, ErrorMessage = "Keep it under 500 characters.")]
    public string Comment { get; set; } = "";

    public List<string> PhotoNames { get; set; } = new();
}

// ---------- Edit Profile forms ----------

public class EditProfileForm
{
    [Required(ErrorMessage = "Enter a username.")]
    [RegularExpression(@"^[A-Za-z0-9._]{3,20}$",
        ErrorMessage = "3 to 20 characters: letters, numbers, dots and underscores.")]
    public string Username { get; set; } = "";

    [StringLength(160, ErrorMessage = "Keep your bio under 160 characters.")]
    public string Bio { get; set; } = "";
}

public class ChangeEmailForm
{
    [Required(ErrorMessage = "Enter an email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";
}

public class ChangePasswordForm
{
    [Required(ErrorMessage = "Enter your current password.")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Enter a new password.")]
    [RegularExpression(@"^(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$",
        ErrorMessage = "At least 8 characters, including a number and a symbol.")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Re-enter your new password.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = "";
}
