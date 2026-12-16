using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    public class User
    {
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";
    public string NormalizedUsername { get; set; } = "";
    public string PasswordHash { get; set; } = "";

    public string Bio { get; set; } = "";
    public string? AvatarUrl { get; set; }   
    public string? CoverUrl { get; set; }    

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateOnly? LastLoginDate { get; set; }

    public int StreakDays { get; set; }

    public void RecordLogin(DateOnly today)
    {
        if (LastLoginDate == today) return;

        StreakDays = LastLoginDate == today.AddDays(-1) ? StreakDays + 1 : 1;
        LastLoginDate = today;
    }

    public int CurrentStreak(DateOnly today) =>
        LastLoginDate is { } last && last >= today.AddDays(-1) ? StreakDays : 0;
    }

    public static class UserNormalizer
    {
    public static string Email(string email) => email.Trim().ToLowerInvariant();
    public static string Username(string username) => username.Trim().ToLowerInvariant();
    }
}
