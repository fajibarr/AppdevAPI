using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using api.Models;
using api.Dtos.User;

namespace api.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<bool> EmailTakenAsync(string email, Guid? exceptUserId = null, CancellationToken ct = default);
        Task<bool> UsernameTakenAsync(string username, Guid? exceptUserId = null, CancellationToken ct = default);

        Task AddAsync(User user, CancellationToken ct = default);
        Task UpdateAsync(User user, CancellationToken ct = default);
    }
}