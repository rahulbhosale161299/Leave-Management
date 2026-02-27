using LeaveManagement.API.Extensions;
using LeaveManagement.Application.DTOs.Common;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Leave;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.API.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ILeaveService leaveService, ILogger<AdminController> logger)
        {
            _leaveService = leaveService;
            _logger = logger;
        }

       
        [HttpGet("leaves")]
        [ProducesResponseType(typeof(ApiResponse<IPagedResponse<ILeaveResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<IPagedResponse<ILeaveResponse>>>> GetAllLeaves([FromQuery] PagedRequest request)
        {
            var result = await _leaveService.GetAllLeavesAsync(request);
            return Ok(ApiResponse<IPagedResponse<ILeaveResponse>>.SuccessResult(result));
        }

        [HttpGet("users")]
        [ProducesResponseType(typeof(ApiResponse<IPagedResponse<IUserResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<IPagedResponse<IUserResponse>>>> users([FromQuery] PagedRequest request)
        {
            var result = await _leaveService.GetAllLeavesAsync(request);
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
            return Ok(ApiResponse<ILeaveResponse>.SuccessResult(result));
        }

       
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

    
        [HttpGet("dashboard/pending-count")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<int>>> GetPendingCount()
        {
            var count = await _leaveService.GetPendingLeaveCountAsync();
            return Ok(ApiResponse<int>.SuccessResult(count));
        }

      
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
