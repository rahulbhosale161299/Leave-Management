using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Enums;

namespace LeaveManagement.Infrastructure.Data.Interfaces
{
    public interface ILeaveRepository : IBaseRepository<LeaveRequest>
    {
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdWithUserAsync(int employeeId);
        Task<IEnumerable<LeaveRequest>> GetAllWithUsersAsync();
        Task<LeaveRequest?> GetByIdWithUsersAsync(int id);
        Task<bool> HasOverlapAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeId = null);
        Task<IEnumerable<LeaveRequest>> GetPendingLeavesAsync();
        Task<IEnumerable<LeaveRequest>> GetLeavesByStatusAsync(LeaveStatus status);
        Task<IEnumerable<LeaveRequest>> GetLeavesByDateRangeAsync(DateTime start, DateTime end);
        Task<int> GetApprovedDaysInYearAsync(int employeeId, int year);
        Task<int> GetPendingCountAsync();
        Task<int> GetApprovedCountAsync();
    }
}
