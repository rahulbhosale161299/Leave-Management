using LeaveManagement.API.Extensions;
using LeaveManagement.Application.DTOs.Common;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Leave;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Services.Interface;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Infrastructure.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.API.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly ILogger<AdminController> _logger;
        private readonly IAuthService _authService;
        private readonly IUserRepository _userRepository;
        public AdminController(ILeaveService leaveService, ILogger<AdminController> logger, IAuthService authService,IUserRepository userRepository)
        {
            _leaveService = leaveService;
            _logger = logger;
            _authService = authService;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Gets all leave requests (Admin/Manager only)
        /// </summary>
        /// <param name="request">Pagination and filtering parameters</param>
        /// <returns>Paginated list of all leaves</returns>
        /// <response code="200">Returns the list of leaves</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have required role</response>
        [HttpGet("leaves")]
        [ProducesResponseType(typeof(ApiResponse<IPagedResponse<ILeaveResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<IPagedResponse<ILeaveResponse>>>> GetAllLeaves([FromQuery] PagedRequest request)
        {
            var result = await _leaveService.GetAllLeavesAsync(request);
            return Ok(ApiResponse<IPagedResponse<ILeaveResponse>>.SuccessResult(result));
        }

        /// <summary>
        /// Gets a specific leave by ID (Admin/Manager only)
        /// </summary>
        /// <param name="id">Leave ID</param>
        /// <returns>Leave details</returns>
        /// <response code="200">Returns the leave</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have required role</response>
        /// <response code="404">If leave not found</response>
        [HttpGet("leaves/{id}")]
        [ProducesResponseType(typeof(ApiResponse<ILeaveResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ILeaveResponse>>> GetLeave(int id)
        {
            var result = await _leaveService.GetLeaveByIdAsync(id);
            return Ok(ApiResponse<ILeaveResponse>.SuccessResult(result));
        }

        /// <summary>
        /// Approves a leave request (Admin/Manager only)
        /// </summary>
        /// <param name="id">Leave ID</param>
        /// <param name="request">Approval remarks</param>
        /// <returns>Updated leave</returns>
        /// <response code="200">Returns the approved leave</response>
        /// <response code="400">If leave cannot be approved</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have required role</response>
        /// <response code="404">If leave not found</response>
        [HttpPost("leaves/{id}/approve")]
        [ProducesResponseType(typeof(ApiResponse<ILeaveResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ILeaveResponse>>> ApproveLeave(int id, [FromBody] UpdateLeaveStatusRequest request)
        {
            var approverId = User.GetUserId();
            var result = await _leaveService.ApproveAsync(id, approverId, request);
            return Ok(ApiResponse<ILeaveResponse>.SuccessResult(result, "Leave approved successfully"));
        }

        /// <summary>
        /// Rejects a leave request (Admin/Manager only)
        /// </summary>
        /// <param name="id">Leave ID</param>
        /// <param name="request">Rejection remarks</param>
        /// <returns>Updated leave</returns>
        /// <response code="200">Returns the rejected leave</response>
        /// <response code="400">If leave cannot be rejected</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have required role</response>
        /// <response code="404">If leave not found</response>
        [HttpPost("leaves/{id}/reject")]
        [ProducesResponseType(typeof(ApiResponse<ILeaveResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ILeaveResponse>>> RejectLeave(int id, [FromBody] UpdateLeaveStatusRequest request)
        {
            var approverId = User.GetUserId();
            var result = await _leaveService.RejectAsync(id, approverId, request);
            return Ok(ApiResponse<ILeaveResponse>.SuccessResult(result, "Leave rejected successfully"));
        }

        /// <summary>
        /// Gets pending leave count (Admin/Manager only)
        /// </summary>
        /// <returns>Pending leave count</returns>
        /// <response code="200">Returns the count</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have required role</response>
        [HttpGet("dashboard/pending-count")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<int>>> GetPendingCount()
        {
            var count = await _leaveService.GetPendingLeaveCountAsync();
            return Ok(ApiResponse<int>.SuccessResult(count));
        }

        /// <summary>
        /// Gets approved leave count (Admin/Manager only)
        /// </summary>
        /// <returns>Approved leave count</returns>
        /// <response code="200">Returns the count</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have required role</response>
        [HttpGet("dashboard/approved-count")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<int>>> GetApprovedCount()
        {
            var count = await _leaveService.GetApprovedLeaveCountAsync();
            return Ok(ApiResponse<int>.SuccessResult(count));
        }
      
    }
}
