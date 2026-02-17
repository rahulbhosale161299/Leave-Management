using LeaveManagement.API.Extensions;
using LeaveManagement.Application.DTOs.Common;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Leave;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Services.Interface;
using LeaveManagement.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(ILeaveService leaveService, ILogger<EmployeeController> logger)
        {
            _leaveService = leaveService;
            _logger = logger;
        }

        /// <summary>
        /// Applies for a new leave
        /// </summary>
        /// <param name="request">Leave application details</param>
        /// <returns>Created leave request</returns>
        /// <response code="200">Returns the created leave</response>
        /// <response code="400">If request is invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="409">If leave overlaps with existing leave</response>
        /// <response code="422">If validation fails</response>
        [HttpPost("apply-leave")]
        [ProducesResponseType(typeof(ApiResponse<ILeaveResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<ApiResponse<ILeaveResponse>>> ApplyLeave([FromBody] ApplyLeaveRequest request)
        {
            var userId = User.GetUserId();
            var result = await _leaveService.ApplyLeaveAsync(userId, request);
            return Ok(ApiResponse<ILeaveResponse>.SuccessResult(result, "Leave applied successfully"));
        }

        /// <summary>
        /// Gets all leaves for the current user
        /// </summary>
        /// <param name="request">Pagination and filtering parameters</param>
        /// <returns>Paginated list of leaves</returns>
        /// <response code="200">Returns the list of leaves</response>
        /// <response code="401">If user is not authenticated</response>
        [HttpGet("my-leaves")]
        [ProducesResponseType(typeof(ApiResponse<IPagedResponse<ILeaveResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<IPagedResponse<ILeaveResponse>>>> MyLeaves([FromQuery] PagedRequest request)
        {
            var userId = User.GetUserId();
            var result = await _leaveService.GetMyLeavesAsync(userId, request);
            return Ok(ApiResponse<IPagedResponse<ILeaveResponse>>.SuccessResult(result));
        }

        /// <summary>
        /// Gets a specific leave by ID
        /// </summary>
        /// <param name="id">Leave ID</param>
        /// <returns>Leave details</returns>
        /// <response code="200">Returns the leave</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have access to this leave</response>
        /// <response code="404">If leave not found</response>
        [HttpGet("leaves/{id}")]
        [ProducesResponseType(typeof(ApiResponse<ILeaveResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ILeaveResponse>>> GetLeave(int id)
        {
            var result = await _leaveService.GetLeaveByIdAsync(id);

            // Ensure user can only see their own leaves
            var userId = User.GetUserId();
            if (result.EmployeeId != userId && !User.IsInRole(AppConstants.Roles.Admin))
            {
                return Forbid();
            }

            return Ok(ApiResponse<ILeaveResponse>.SuccessResult(result));
        }

        /// <summary>
        /// Cancels a pending leave request
        /// </summary>
        /// <param name="id">Leave ID</param>
        /// <returns>Success message</returns>
        /// <response code="200">If leave cancelled successfully</response>
        /// <response code="400">If leave cannot be cancelled</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user doesn't have permission</response>
        /// <response code="404">If leave not found</response>
        [HttpDelete("leaves/{id}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> CancelLeave(int id)
        {
            var userId = User.GetUserId();
            await _leaveService.CancelLeaveAsync(id, userId);
            return Ok(ApiResponse.SuccessResult("Leave cancelled successfully"));
        }
    }
}
