using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using api.Interfaces;
using api.Models;
using api.Data;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;
using api.Dtos.User;

namespace api.Repository;

public class UserRepository(ApplicationDBContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = UserNormalizer.Email(email);
        return db.Users.FirstOrDefaultAsync(u => u.Email == normalized, ct);
    }

    public Task<bool> EmailTakenAsync(string email, Guid? exceptUserId = null, CancellationToken ct = default)
    {
        var normalized = UserNormalizer.Email(email);
        return db.Users.AnyAsync(
            u => u.Email == normalized && (exceptUserId == null || u.Id != exceptUserId), ct);
    }

    public Task<bool> UsernameTakenAsync(string username, Guid? exceptUserId = null, CancellationToken ct = default)
    {
        var normalized = UserNormalizer.Username(username);
        return db.Users.AnyAsync(
            u => u.NormalizedUsername == normalized && (exceptUserId == null || u.Id != exceptUserId), ct);
    }

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        // Tracked entities are saved by change tracking (only changed columns are written).
        if (db.Entry(user).State == EntityState.Detached)
            db.Users.Update(user);

        await db.SaveChangesAsync(ct);
    }
}