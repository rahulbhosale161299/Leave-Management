using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Enums;
using LeaveManagement.Infrastructure.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Infrastructure.Data.Repositories
{
    public class LeaveRepository : BaseRepository<LeaveRequest>, ILeaveRepository
    {
        public LeaveRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId)
        {
            return await DbSet
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdWithUserAsync(int employeeId)
        {
            return await DbSet
                .Include(l => l.Employee)
                .Include(l => l.Approver)
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetAllWithUsersAsync()
        {
            return await DbSet
                .Include(l => l.Employee)
                .Include(l => l.Approver)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<LeaveRequest?> GetByIdWithUsersAsync(int id)
        {
            return await DbSet
                .Include(l => l.Employee)
                .Include(l => l.Approver)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<bool> HasOverlapAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeId = null)
        {
            var query = DbSet.Where(l =>
                l.EmployeeId == employeeId &&
                l.Status != LeaveStatus.Rejected &&
                l.Status != LeaveStatus.Cancelled &&
                !(l.EndDate < startDate || l.StartDate > endDate));

            if (excludeId.HasValue)
            {
                query = query.Where(l => l.Id != excludeId);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetPendingLeavesAsync()
        {
            return await DbSet
                .Include(l => l.Employee)
                .Where(l => l.Status == LeaveStatus.Pending)
                .OrderBy(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetLeavesByStatusAsync(LeaveStatus status)
        {
            return await DbSet
                .Include(l => l.Employee)
                .Where(l => l.Status == status)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetLeavesByDateRangeAsync(DateTime start, DateTime end)
        {
            return await DbSet
                .Include(l => l.Employee)
                .Where(l => l.StartDate >= start && l.EndDate <= end)
                .OrderBy(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<int> GetApprovedDaysInYearAsync(int employeeId, int year)
        {
            var leaves = await DbSet
                .Where(l => l.EmployeeId == employeeId &&
                           l.Status == LeaveStatus.Approved &&
                           l.StartDate.Year == year)
                .ToListAsync();

            return leaves.Sum(l => (l.EndDate - l.StartDate).Days + 1);
        }

        public async Task<int> GetPendingCountAsync()
        {
            return await DbSet.CountAsync(l => l.Status == LeaveStatus.Pending);
        }

        public async Task<int> GetApprovedCountAsync()
        {
            return await DbSet.CountAsync(l => l.Status == LeaveStatus.Approved);
        }
    }
}
