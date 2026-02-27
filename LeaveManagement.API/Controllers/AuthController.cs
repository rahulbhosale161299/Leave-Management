using LeaveManagement.API.Extensions;
using LeaveManagement.Application.DTOs.Common;
using LeaveManagement.Application.DTOs.Common.Interface;
using LeaveManagement.Application.DTOs.Requests.Auth;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Services.Interface;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Infrastructure.Data.Interfaces;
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
        private readonly IUserRepository _UserRepository;

        public AuthController(IAuthService authService, ILogger<AuthController> logger,IUserRepository userRepository)
        {
            _authService = authService;
            _logger = logger;
            _UserRepository = userRepository;
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>JWT token and user information</returns>
        /// <response code="200">Returns the JWT token</response>
        /// <response code="401">If credentials are invalid</response>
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

        /// <summary>
        /// Registers a new user
        /// </summary>
        /// <param name="request">Registration details</param>
        /// <returns>JWT token and user information</returns>
        /// <response code="200">Returns the JWT token</response>
        /// <response code="409">If email already exists</response>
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

        /// <summary>
        /// Refreshes an expired JWT token
        /// </summary>
        /// <param name="refreshToken">Refresh token</param>
        /// <returns>New JWT token</returns>
        /// <response code="200">Returns new JWT token</response>
        /// <response code="401">If refresh token is invalid</response>
        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(ApiResponse<IAuthResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<IAuthResponse>>> RefreshToken([FromBody] string refreshToken)
        {
            var result = await _authService.RefreshTokenAsync(refreshToken);
            return Ok(ApiResponse<IAuthResponse>.SuccessResult(result, "Token refreshed successfully"));
        }

        /// <summary>
        /// Logs out the current user
        /// </summary>
        /// <returns>Success message</returns>
        /// <response code="200">If logout successful</response>
        /// <response code="401">If user is not authenticated</response>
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

        /// <summary>
        /// Changes the password for the current user
        /// </summary>
        /// <param name="request">Password change details</param>
        /// <returns>Success message</returns>
        /// <response code="200">If password changed successfully</response>
        /// <response code="400">If current password is incorrect</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="422">If validation fails</response>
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

        /// <summary>
        /// Initiates password reset process
        /// </summary>
        /// <param name="request">Email address</param>
        /// <returns>Success message</returns>
        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            await _authService.ForgotPasswordAsync(request);
            return Ok(ApiResponse.SuccessResult("If the email exists, a reset link will be sent"));
        }

        /// <summary>
        /// Resets password using token
        /// </summary>
        /// <param name="request">Reset password details</param>
        /// <returns>Success message</returns>
        /// <response code="200">If password reset successful</response>
        /// <response code="404">If user not found</response>
        /// <response code="422">If validation fails</response>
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
            return await _UserRepository.GetActiveUsersAsync();
        }
    }
}
