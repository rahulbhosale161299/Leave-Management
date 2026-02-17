using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Infrastructure.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Infrastructure.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await DbSet
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetWithLeavesAsync(int id)
        {
            return await DbSet
                .Include(u => u.LeaveRequests)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !await DbSet.AnyAsync(u => u.Email == email && u.Id != excludeId);
            }
            return !await DbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetActiveUsersAsync()
        {
            return await DbSet
                .Where(u => u.IsActive)
                .OrderBy(u => u.FirstName)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetByRoleAsync(string role)
        {
            return await DbSet
                .Where(u => u.Role.ToString() == role && u.IsActive)
                .OrderBy(u => u.FirstName)
                .ToListAsync();
        }

        public async Task UpdateLastLoginAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.LastLoginAt = DateTime.UtcNow;
                Update(user);
            }
        }

        public async Task UpdateRefreshTokenAsync(int userId, string? refreshToken, DateTime? expiryTime)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = expiryTime;
                Update(user);
            }
        }
    }
}
