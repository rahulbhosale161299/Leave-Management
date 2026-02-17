using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Leave.Interface;
using LeaveManagement.Application.DTOs.Responses.Interface;

namespace LeaveManagement.Application.Services.Interface
{
    public interface ILeaveService
    {
        Task<ILeaveResponse> ApplyLeaveAsync(int userId, IApplyLeaveRequest request);
        Task<IPagedResponse<ILeaveResponse>> GetMyLeavesAsync(int userId, IPagedRequest request);
        Task<IPagedResponse<ILeaveResponse>> GetAllLeavesAsync(IPagedRequest request);
        Task<ILeaveResponse> GetLeaveByIdAsync(int leaveId);
        Task<ILeaveResponse> ApproveAsync(int leaveId, int approverId, IUpdateLeaveStatusRequest request);
        Task<ILeaveResponse> RejectAsync(int leaveId, int approverId, IUpdateLeaveStatusRequest request);
        Task<bool> CancelLeaveAsync(int leaveId, int userId);
        Task<int> GetPendingLeaveCountAsync();
        Task<int> GetApprovedLeaveCountAsync();
        Task<bool> HasOverlappingLeaveAsync(int userId, DateTime startDate, DateTime endDate, int? excludeId = null);
    }
}
