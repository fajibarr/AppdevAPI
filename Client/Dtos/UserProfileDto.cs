namespace Client.Dtos;

public class UserProfileDto
{
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Bio { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public string? CoverUrl { get; set; }
    public int StreakDays { get; set; }
}