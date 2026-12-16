using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using api.Dtos.User;
using api.Models;

namespace api.Mapper;

public static class UserMapper
{
    public static UserDto ToDto(this User user) => new()
    {
        Email = user.Email,
        Username = user.Username
    };

    public static UserProfileDto ToProfile(this User user, DateOnly today) => new()
    {
        Username = user.Username,
        Email = user.Email,
        Bio = user.Bio,
        AvatarUrl = user.AvatarUrl,
        CoverUrl = user.CoverUrl,
        StreakDays = user.CurrentStreak(today)
    };

    public static User ToUser(this RegisterRequest req)
    {
        var username = req.Username.Trim();
        return new User
        {
            Email = UserNormalizer.Email(req.Email),
            Username = username,
            NormalizedUsername = UserNormalizer.Username(username)
        };
    }

    public static void ApplyTo(this UpdateProfileRequest req, User user)
    {
        var username = req.Username.Trim();
        user.Username = username;
        user.NormalizedUsername = UserNormalizer.Username(username);
        user.Bio = req.Bio.Trim();
    }
}