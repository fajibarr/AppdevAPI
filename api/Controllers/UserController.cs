using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using api.Mapper;
using api.Models;
using api.Repository;
using api.Interfaces;
using api.Dtos.User;

namespace api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UserController(
    IUserRepository users,
    IPasswordHasher<User> hasher,
    IConfiguration config) : ControllerBase
{
    private readonly TimeZoneInfo streakZone = ResolveZone(config["App:TimeZone"]);

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Register(RegisterRequest req, CancellationToken ct)
    {
        var user = req.ToUser();

        if (await users.EmailTakenAsync(user.Email, ct: ct))
            return Conflict(new ApiError("That email is already registered."));
        if (await users.UsernameTakenAsync(user.Username, ct: ct))
            return Conflict(new ApiError("That username is already taken."));

        user.PasswordHash = hasher.HashPassword(user, req.Password);

        try { await users.AddAsync(user, ct); }
        catch (DbUpdateException)
        {
            return Conflict(new ApiError("That email or username is already taken."));
        }

        return Ok(user.ToDto());
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Login(LoginRequest req, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(req.Email, ct);
        var result = user is null
            ? PasswordVerificationResult.Failed
            : hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);

        if (user is null || result == PasswordVerificationResult.Failed)
            return Unauthorized(new ApiError("Invalid email or password."));

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = hasher.HashPassword(user, req.Password);

        user.RecordLogin(Today());
        await users.UpdateAsync(user, ct);

        await SignInAsync(user);
        return Ok(user.ToDto());
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMe(CancellationToken ct)
    {
        var user = await CurrentUserAsync(ct);
        return user is null ? await SessionExpiredAsync() : Ok(user.ToProfile(Today()));
    }

    [HttpPut("me/profile")]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(UpdateProfileRequest req, CancellationToken ct)
    {
        var user = await CurrentUserAsync(ct);
        if (user is null) return await SessionExpiredAsync();

        if (await users.UsernameTakenAsync(req.Username, user.Id, ct))
            return Conflict(new ApiError("That username is already taken."));

        req.ApplyTo(user);

        try { await users.UpdateAsync(user, ct); }
        catch (DbUpdateException) { return Conflict(new ApiError("That username is already taken.")); }

        await SignInAsync(user); // keep the Name claim in the cookie current
        return Ok(user.ToProfile(Today()));
    }

    [HttpPut("me/email")]
    public async Task<ActionResult<UserProfileDto>> UpdateEmail(ChangeEmailRequest req, CancellationToken ct)
    {
        var user = await CurrentUserAsync(ct);
        if (user is null) return await SessionExpiredAsync();

        var newEmail = UserNormalizer.Email(req.Email);
        if (newEmail == user.Email)
            return BadRequest(new ApiError("That is already your email address."));
        if (await users.EmailTakenAsync(newEmail, user.Id, ct))
            return Conflict(new ApiError("That email is already registered."));

        user.Email = newEmail;
        try { await users.UpdateAsync(user, ct); }
        catch (DbUpdateException) { return Conflict(new ApiError("That email is already registered.")); }

        await SignInAsync(user); // keep the Email claim in the cookie current
        return Ok(user.ToProfile(Today()));
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req, CancellationToken ct)
    {
        var user = await CurrentUserAsync(ct);
        if (user is null) return await SessionExpiredAsync();

        if (hasher.VerifyHashedPassword(user, user.PasswordHash, req.CurrentPassword) == PasswordVerificationResult.Failed)
            return BadRequest(new ApiError("Current password is incorrect."));
        if (req.NewPassword == req.CurrentPassword)
            return BadRequest(new ApiError("Choose a password different from your current one."));

        user.PasswordHash = hasher.HashPassword(user, req.NewPassword);
        await users.UpdateAsync(user, ct);
        return NoContent();
    }

    [HttpPut("me/avatar")]
    public Task<ActionResult<UserProfileDto>> UpdateAvatar(UpdatePhotoRequest req, CancellationToken ct) =>
        UpdatePhotoAsync(req, (u, url) => u.AvatarUrl = url, ct);

    [HttpPut("me/cover")]
    public Task<ActionResult<UserProfileDto>> UpdateCover(UpdatePhotoRequest req, CancellationToken ct) =>
        UpdatePhotoAsync(req, (u, url) => u.CoverUrl = url, ct);

    private async Task<ActionResult<UserProfileDto>> UpdatePhotoAsync(
    UpdatePhotoRequest req, Action<User, string?> apply, CancellationToken ct)
    {
        var user = await CurrentUserAsync(ct);
        if (user is null) return await SessionExpiredAsync();
        var url = string.IsNullOrWhiteSpace(req.Url) ? null : req.Url.Trim();
        if (url is not null && !IsValidPhotoUrl(url))
        return BadRequest(new ApiError("Invalid photo URL."));

        apply(user, url);
        await users.UpdateAsync(user, ct);
        return Ok(user.ToProfile(Today()));
    }

    private static bool IsValidPhotoUrl(string url)
    {
    if (url.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase) && !url.Contains(".."))
        return true;
    if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        return true;
        return false;
    }

    [HttpPost("me/avatar/upload")]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public Task<ActionResult<object>> UploadAvatar(IFormFile file, CancellationToken ct) =>
        SavePhotoAsync(file, "avatars", 2 * 1024 * 1024, ct);

    [HttpPost("me/cover/upload")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public Task<ActionResult<object>> UploadCover(IFormFile file, CancellationToken ct) =>
        SavePhotoAsync(file, "covers", 5 * 1024 * 1024, ct);

    private async Task<ActionResult<object>> SavePhotoAsync(
        IFormFile? file, string subFolder, long maxBytes, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new ApiError("No file uploaded."));

        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExts.Contains(ext))
            return BadRequest(new ApiError("Only JPG, PNG, and WebP images are allowed."));

        if (file.Length > maxBytes)
            return BadRequest(new ApiError($"Image must be {maxBytes / (1024 * 1024)} MB or smaller."));

        var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", subFolder);
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await file.CopyToAsync(stream, ct);

        return Ok(new { url = $"/uploads/{subFolder}/{fileName}" });
    }

    private DateOnly Today() =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, streakZone));

    private static TimeZoneInfo ResolveZone(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return TimeZoneInfo.Utc;
        try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.Utc; }
    }

    private Guid? CurrentUserId() =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    private async Task<User?> CurrentUserAsync(CancellationToken ct) =>
        CurrentUserId() is { } id ? await users.GetByIdAsync(id, ct) : null;

    // Cookie is valid but the user row is gone: drop the cookie.
    private async Task<ActionResult> SessionExpiredAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Unauthorized(new ApiError("Your session has expired. Please log in again."));
    }

    private Task SignInAsync(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email)
        };
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }
}
