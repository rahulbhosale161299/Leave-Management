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

        
        /// <response code="409">If leave overlaps with existing leave</response>
       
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

        
        [HttpGet("my-leaves")]
        [ProducesResponseType(typeof(ApiResponse<IPagedResponse<ILeaveResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<IPagedResponse<ILeaveResponse>>>> MyLeaves([FromQuery] PagedRequest request)
        {
            var userId = User.GetUserId();
            var result = await _leaveService.GetMyLeavesAsync(userId, request);
            return Ok(ApiResponse<IPagedResponse<ILeaveResponse>>.SuccessResult(result));
        }

        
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
