using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

// Application Layer Usings
using LeaveManagement.Application.DTOs.Common;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Leave;
using LeaveManagement.Application.DTOs.Requests.Leave.Interface;
using LeaveManagement.Application.DTOs.Responses;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Exceptions;
using LeaveManagement.Application.Services.Interface;
using LeaveManagement.Application.Validators.Interface;

// Domain Layer Usings
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Enums;

// Shared Layer Usings
using LeaveManagement.Shared.Constants;
using LeaveManagement.Shared.Helpers;

// Infrastructure Layer Usings (Interfaces only)
using LeaveManagement.Infrastructure.Data.Interfaces;  // For IUnitOfWork
using LeaveManagement.Infrastructure.Caching;          // For ICacheService
using LeaveManagement.Application.DTOs.Common;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Leave;
using LeaveManagement.Application.DTOs.Requests.Leave.Interface;
using LeaveManagement.Application.DTOs.Responses;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Validators.Interface;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Enums;
using LeaveManagement.Shared.Constants;
using LeaveManagement.Shared.Helpers;

namespace LeaveManagement.Application.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LeaveService> _logger;
        private readonly ICacheService _cache;
        private readonly IValidator<ApplyLeaveRequest> _applyLeaveValidator;

        public LeaveService(
            IUnitOfWork unitOfWork,
            ILogger<LeaveService> logger,
            ICacheService cache,
            IValidator<ApplyLeaveRequest> applyLeaveValidator)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _cache = cache;
            _applyLeaveValidator = applyLeaveValidator;
        }

        public async Task<ILeaveResponse> ApplyLeaveAsync(int userId, IApplyLeaveRequest request)
        {
            Guard.AgainstZeroOrNegative(userId, nameof(userId));

            // Validate request
            var validationResult = await _applyLeaveValidator.ValidateAsync((ApplyLeaveRequest)request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            _logger.LogInformation("Applying leave for user {UserId}", userId);

            // Check for overlapping leaves
            var hasOverlap = await HasOverlappingLeaveAsync(userId, request.StartDate, request.EndDate);
            if (hasOverlap)
            {
                throw new ConflictException(ErrorMessages.OverlappingLeave);
            }

            // Get user to verify existence
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            // Create leave request
            var leave = new LeaveRequest
            {
                EmployeeId = userId,
                LeaveType = request.LeaveType,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Reason = Guard.AgainstNullOrWhiteSpace(request.Reason, nameof(request.Reason)),
                Status = LeaveStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.Leaves.Add(leave);
            await _unitOfWork.SaveChangesAsync();

            // Clear cache by pattern
            await _cache.RemoveByPatternAsync($"leaves_user_{userId}.*");
            await _cache.RemoveByPatternAsync("all_leaves.*");
            await _cache.RemoveAsync(AppConstants.CacheKeys.PendingLeaveCount);

            _logger.LogInformation("Leave applied successfully. LeaveId: {LeaveId}", leave.Id);

            return await MapToLeaveResponse(leave);
        }

        public async Task<IPagedResponse<ILeaveResponse>> GetMyLeavesAsync(int userId, IPagedRequest request)
        {
            Guard.AgainstZeroOrNegative(userId, nameof(userId));

            var cacheKey = $"{AppConstants.CacheKeys.LeavesByUser(userId)}_page{request.PageNumber}_search{request.SearchTerm}_sort{request.SortBy}{request.SortAscending}";

            return await _cache.GetOrSetAsync(cacheKey, async () =>
            {
                var leaves = await _unitOfWork.Leaves.GetByEmployeeIdWithUserAsync(userId);

                var query = leaves.AsQueryable();

                // Apply search
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var searchTerm = request.SearchTerm.ToLower();
                    query = query.Where(l =>
                        l.Reason.ToLower().Contains(searchTerm) ||
                        l.LeaveType.ToString().ToLower().Contains(searchTerm) ||
                        l.Status.ToString().ToLower().Contains(searchTerm));
                }

                // Apply sorting
                query = (request.SortBy?.ToLower(), request.SortAscending) switch
                {
                    ("startdate", true) => query.OrderBy(l => l.StartDate),
                    ("startdate", false) => query.OrderByDescending(l => l.StartDate),
                    ("enddate", true) => query.OrderBy(l => l.EndDate),
                    ("enddate", false) => query.OrderByDescending(l => l.EndDate),
                    ("type", true) => query.OrderBy(l => l.LeaveType),
                    ("type", false) => query.OrderByDescending(l => l.LeaveType),
                    ("status", true) => query.OrderBy(l => l.Status),
                    ("status", false) => query.OrderByDescending(l => l.Status),
                    _ => query.OrderByDescending(l => l.CreatedAt)
                };

                var totalCount = query.Count();
                var items = query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var responses = await Task.WhenAll(items.Select(MapToLeaveResponse));

                return new PagedResponse<ILeaveResponse>(
                    responses.Cast<ILeaveResponse>().ToList(),
                    totalCount,
                    request.PageNumber,
                    request.PageSize);
            }, TimeSpan.FromMinutes(5));
        }

        public async Task<IPagedResponse<ILeaveResponse>> GetAllLeavesAsync(IPagedRequest request)
        {
            var cacheKey = $"{AppConstants.CacheKeys.AllLeaves}_page{request.PageNumber}_search{request.SearchTerm}_sort{request.SortBy}{request.SortAscending}";

            return await _cache.GetOrSetAsync(cacheKey, async () =>
            {
                var leaves = await _unitOfWork.Leaves.GetAllWithUsersAsync();

                var query = leaves.AsQueryable();

                // Apply search
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var searchTerm = request.SearchTerm.ToLower();
                    query = query.Where(l =>
                        l.Reason.ToLower().Contains(searchTerm) ||
                        (l.Employee != null && l.Employee.FullName.ToLower().Contains(searchTerm)) ||
                        l.LeaveType.ToString().ToLower().Contains(searchTerm) ||
                        l.Status.ToString().ToLower().Contains(searchTerm));
                }

                // Apply sorting
                query = (request.SortBy?.ToLower(), request.SortAscending) switch
                {
                    ("employee", true) => query.OrderBy(l => l.Employee!.FullName),
                    ("employee", false) => query.OrderByDescending(l => l.Employee!.FullName),
                    ("startdate", true) => query.OrderBy(l => l.StartDate),
                    ("startdate", false) => query.OrderByDescending(l => l.StartDate),
                    ("status", true) => query.OrderBy(l => l.Status),
                    ("status", false) => query.OrderByDescending(l => l.Status),
                    _ => query.OrderByDescending(l => l.CreatedAt)
                };

                var totalCount = query.Count();
                var items = query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var responses = await Task.WhenAll(items.Select(MapToLeaveResponse));

                return new PagedResponse<ILeaveResponse>(
                    responses.Cast<ILeaveResponse>().ToList(),
                    totalCount,
                    request.PageNumber,
                    request.PageSize);
            }, TimeSpan.FromMinutes(5));
        }

        public async Task<ILeaveResponse> GetLeaveByIdAsync(int leaveId)
        {
            Guard.AgainstZeroOrNegative(leaveId, nameof(leaveId));

            var cacheKey = AppConstants.CacheKeys.LeaveById(leaveId);

            return await _cache.GetOrSetAsync(cacheKey, async () =>
            {
                var leave = await _unitOfWork.Leaves.GetByIdWithUsersAsync(leaveId);
                if (leave == null)
                {
                    throw new NotFoundException(ErrorMessages.LeaveNotFound);
                }

                return await MapToLeaveResponse(leave);
            }, TimeSpan.FromMinutes(5));
        }

        public async Task<ILeaveResponse> ApproveAsync(int leaveId, int approverId, IUpdateLeaveStatusRequest request)
        {
            Guard.AgainstZeroOrNegative(leaveId, nameof(leaveId));
            Guard.AgainstZeroOrNegative(approverId, nameof(approverId));

            _logger.LogInformation("Approving leave {LeaveId} by approver {ApproverId}", leaveId, approverId);

            var leave = await _unitOfWork.Leaves.GetByIdWithUsersAsync(leaveId);
            if (leave == null)
            {
                throw new NotFoundException(ErrorMessages.LeaveNotFound);
            }

            if (leave.Status != LeaveStatus.Pending)
            {
                throw new BadRequestException(ErrorMessages.LeaveNotPending);
            }

            leave.Status = LeaveStatus.Approved;
            leave.AdminRemarks = request.Remarks;
            leave.ApprovedBy = approverId;
            leave.ApprovedAt = DateTime.UtcNow;
            leave.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            // Clear cache
            await _cache.RemoveAsync(AppConstants.CacheKeys.LeaveById(leaveId));
            await _cache.RemoveByPatternAsync($"leaves_user_{leave.EmployeeId}.*");
            await _cache.RemoveByPatternAsync("all_leaves.*");
            await _cache.RemoveAsync(AppConstants.CacheKeys.PendingLeaveCount);
            await _cache.RemoveAsync(AppConstants.CacheKeys.ApprovedLeaveCount);

            _logger.LogInformation("Leave {LeaveId} approved successfully", leaveId);

            return await MapToLeaveResponse(leave);
        }

        public async Task<ILeaveResponse> RejectAsync(int leaveId, int approverId, IUpdateLeaveStatusRequest request)
        {
            Guard.AgainstZeroOrNegative(leaveId, nameof(leaveId));
            Guard.AgainstZeroOrNegative(approverId, nameof(approverId));

            _logger.LogInformation("Rejecting leave {LeaveId} by approver {ApproverId}", leaveId, approverId);

            var leave = await _unitOfWork.Leaves.GetByIdWithUsersAsync(leaveId);
            if (leave == null)
            {
                throw new NotFoundException(ErrorMessages.LeaveNotFound);
            }

            if (leave.Status != LeaveStatus.Pending)
            {
                throw new BadRequestException(ErrorMessages.LeaveNotPending);
            }

            leave.Status = LeaveStatus.Rejected;
            leave.AdminRemarks = request.Remarks;
            leave.ApprovedBy = approverId;
            leave.ApprovedAt = DateTime.UtcNow;
            leave.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            // Clear cache
            await _cache.RemoveAsync(AppConstants.CacheKeys.LeaveById(leaveId));
            await _cache.RemoveByPatternAsync($"leaves_user_{leave.EmployeeId}.*");
            await _cache.RemoveByPatternAsync("all_leaves.*");
            await _cache.RemoveAsync(AppConstants.CacheKeys.PendingLeaveCount);

            _logger.LogInformation("Leave {LeaveId} rejected successfully", leaveId);

            return await MapToLeaveResponse(leave);
        }

        public async Task<bool> CancelLeaveAsync(int leaveId, int userId)
        {
            Guard.AgainstZeroOrNegative(leaveId, nameof(leaveId));
            Guard.AgainstZeroOrNegative(userId, nameof(userId));

            var leave = await _unitOfWork.Leaves.GetByIdAsync(leaveId);
            if (leave == null)
            {
                throw new NotFoundException(ErrorMessages.LeaveNotFound);
            }

            // Only the employee who created the leave can cancel it
            if (leave.EmployeeId != userId)
            {
                throw new ForbiddenException(ErrorMessages.Unauthorized);
            }

            // Can only cancel pending leaves
            if (leave.Status != LeaveStatus.Pending)
            {
                throw new BadRequestException(ErrorMessages.CannotCancelLeave);
            }

            leave.Status = LeaveStatus.Cancelled;
            leave.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            // Clear cache
            await _cache.RemoveAsync(AppConstants.CacheKeys.LeaveById(leaveId));
            await _cache.RemoveByPatternAsync($"leaves_user_{userId}.*");
            await _cache.RemoveAsync(AppConstants.CacheKeys.PendingLeaveCount);

            return true;
        }

        public async Task<int> GetPendingLeaveCountAsync()
        {
            return await _cache.GetOrSetAsync(AppConstants.CacheKeys.PendingLeaveCount, async () =>
            {
                return await _unitOfWork.Leaves.GetPendingCountAsync();
            }, TimeSpan.FromMinutes(5));
        }

        public async Task<int> GetApprovedLeaveCountAsync()
        {
            return await _cache.GetOrSetAsync(AppConstants.CacheKeys.ApprovedLeaveCount, async () =>
            {
                return await _unitOfWork.Leaves.GetApprovedCountAsync();
            }, TimeSpan.FromMinutes(5));
        }

        public async Task<bool> HasOverlappingLeaveAsync(int userId, DateTime startDate, DateTime endDate, int? excludeId = null)
        {
            return await _unitOfWork.Leaves.HasOverlapAsync(userId, startDate, endDate, excludeId);
        }

        private async Task<LeaveResponse> MapToLeaveResponse(LeaveRequest leave)
        {
            return new LeaveResponse
            {
                Id = leave.Id,
                EmployeeId = leave.EmployeeId,
                EmployeeName = leave.Employee?.FullName ?? "Unknown",
                LeaveType = leave.LeaveType,
                Status = leave.Status,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                TotalDays = leave.TotalDays,
                Reason = leave.Reason,
                AdminRemarks = leave.AdminRemarks,
                ApprovedBy = leave.ApprovedBy,
                ApproverName = leave.Approver?.FullName,
                ApprovedAt = leave.ApprovedAt,
                CreatedAt = leave.CreatedAt
            };
        }
    }
}
