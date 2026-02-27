using LeaveManagement.API.Extensions;
using LeaveManagement.Application.DTOs.Common;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Auth;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Services.Interface;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Infrastructure.Data.Interfaces;
using LeaveManagement.Infrastructure.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        private readonly IUserRepository _userRepository;

        public AuthController(IAuthService authService, ILogger<AuthController> logger, IUserRepository userRepository)
        {
            _authService = authService;
            _logger = logger;
            _userRepository = userRepository;

        }

       
        /// <response code="422">If validation fails</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<IAuthResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<ApiResponse<IAuthResponse>>> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return Ok(ApiResponse<IAuthResponse>.SuccessResult(result, "Login successful"));
        }


        /// <response code="422">If validation fails</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<IAuthResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<ApiResponse<IAuthResponse>>> Register([FromBody] RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return Ok(ApiResponse<IAuthResponse>.SuccessResult(result, "Registration successful"));
        }

        
        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(ApiResponse<IAuthResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<IAuthResponse>>> RefreshToken([FromBody] string refreshToken)
        {
            var result = await _authService.RefreshTokenAsync(refreshToken);
            return Ok(ApiResponse<IAuthResponse>.SuccessResult(result, "Token refreshed successfully"));
        }

        
        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse>> Logout()
        {
            var userId = User.GetUserId();
            await _authService.LogoutAsync(userId);
            return Ok(ApiResponse.SuccessResult("Logged out successfully"));
        }

       
        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<ApiResponse>> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userId = User.GetUserId();
            await _authService.ChangePasswordAsync(userId, request);
            return Ok(ApiResponse.SuccessResult("Password changed successfully"));
        }

        
        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            await _authService.ForgotPasswordAsync(request);
            return Ok(ApiResponse.SuccessResult("If the email exists, a reset link will be sent"));
        }

        
        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<ApiResponse>> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            await _authService.ResetPasswordAsync(request);
            return Ok(ApiResponse.SuccessResult("Password reset successfully"));
        }


        [AllowAnonymous]
        [HttpGet("UsersDetails")]
        [ProducesResponseType(typeof(ApiResponse<IPagedResponse<ILeaveResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetActiveUsersAsync();
        }
    }
}
