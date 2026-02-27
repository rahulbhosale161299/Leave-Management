// Application Layer Usings
using LeaveManagement.Application.DTOs.Requests.Auth;
using LeaveManagement.Application.DTOs.Requests.Auth.Interface;
using LeaveManagement.Application.DTOs.Responses;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Application.Exceptions;
using LeaveManagement.Application.Services.Interface;
using LeaveManagement.Application.Validators.Interface;
// Domain Layer Usings
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Enums;
using LeaveManagement.Infrastructure.Caching;          // For ICacheService
using LeaveManagement.Infrastructure.Caching;
// Infrastructure Layer Usings (Interfaces only)
using LeaveManagement.Infrastructure.Data.Interfaces;  // For IUnitOfWork
// Infrastructure Layer Usings (THIS IS THE KEY - ADD THESE)
using LeaveManagement.Infrastructure.Data.Interfaces;  // For IUnitOfWork
using LeaveManagement.Infrastructure.Security;         // For IJwtTokenGenerator, IPasswordHasher
using LeaveManagement.Infrastructure.Security.Interfaces;
// Shared Layer Usings
using LeaveManagement.Shared.Constants;
using LeaveManagement.Shared.Constants;
using LeaveManagement.Shared.Constants;
using LeaveManagement.Shared.Helpers;
using LeaveManagement.Shared.Helpers;
using LeaveManagement.Shared.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace LeaveManagement.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<AuthService> _logger;
        private readonly ICacheService _cache;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<ChangePasswordRequest> _changePasswordValidator;

        public AuthService(
            IUnitOfWork unitOfWork,
            IJwtTokenGenerator jwtTokenGenerator,
            IPasswordHasher passwordHasher,
            ILogger<AuthService> logger,
            ICacheService cache,
            IValidator<LoginRequest> loginValidator,
            IValidator<RegisterRequest> registerValidator,
            IValidator<ChangePasswordRequest> changePasswordValidator)
        {
            _unitOfWork = unitOfWork;
            _jwtTokenGenerator = jwtTokenGenerator;
            _passwordHasher = passwordHasher;
            _logger = logger;
            _cache = cache;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
            _changePasswordValidator = changePasswordValidator;
        }

        // Rest of your AuthService implementation remains the same...
        public async Task<IAuthResponse> LoginAsync(ILoginRequest request)
        {
            // Your existing code
            var validationResult = await _loginValidator.ValidateAsync((LoginRequest)request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            _logger.LogInformation("Login attempt for email: {Email}", request.Email);

            // Try to get user from cache first
            var cacheKey = $"user_email_{request.Email}";
            var user = await _cache.GetAsync<User>(cacheKey);

            if (user == null)
            {
                user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
                if (user != null)
                {
                    // Cache for 5 minutes
                    await _cache.SetAsync(cacheKey, user, TimeSpan.FromMinutes(5));
                }
            }

            if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Failed login attempt for email: {Email}", request.Email);
                throw new UnauthorizedException(ErrorMessages.InvalidCredentials);
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("Inactive account login attempt: {Email}", request.Email);
                throw new UnauthorizedException(ErrorMessages.AccountDeactivated);
            }

            // Update last login and refresh token
            user.LastLoginAt = DateTime.UtcNow;
            user.RefreshToken = _jwtTokenGenerator.GenerateRefreshToken();
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _unitOfWork.SaveChangesAsync();

            // Generate token
            var token = _jwtTokenGenerator.GenerateToken(user);

            _logger.LogInformation("User {Email} logged in successfully", request.Email);

            // Clear and update cache
            await _cache.RemoveAsync(cacheKey);
            await _cache.SetAsync($"user_{user.Id}", user, TimeSpan.FromMinutes(5));

            return new AuthResponse
            {
                Token = token,
                RefreshToken = user.RefreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                User = MapToUserResponse(user)
            };
        }

        public async Task<IAuthResponse> RegisterAsync(IRegisterRequest request)
        {
            // Validate request
            var validationResult = await _registerValidator.ValidateAsync((RegisterRequest)request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            _logger.LogInformation("Registering new user: {Email}", request.Email);

            // Check if email exists
            var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new ConflictException(ErrorMessages.EmailAlreadyExists);
            }

            // Create user
            var user = new User
            {
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                Gender = request.Gender,
                DateOfBirth = Convert.ToDateTime(request.DateOfBirth),
                Role = UserRole.Employee,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                RefreshToken = _jwtTokenGenerator.GenerateRefreshToken(),
                RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7)
            };

            _unitOfWork.Users.Add(user);
            await _unitOfWork.SaveChangesAsync();

            // Generate token
            var token = _jwtTokenGenerator.GenerateToken(user);

            _logger.LogInformation("User {Email} registered successfully", request.Email);

            // Cache the new user
            await _cache.SetAsync($"user_{user.Id}", user, TimeSpan.FromMinutes(5));
            await _cache.SetAsync($"user_email_{user.Email}", user, TimeSpan.FromMinutes(5));

            return new AuthResponse
            {
                Token = token,
                RefreshToken = user.RefreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                User = MapToUserResponse(user)
            };
        }

        public async Task<IAuthResponse> RefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken))
            {
                throw new UnauthorizedException(ErrorMessages.InvalidRefreshToken);
            }

            var user = await _unitOfWork.Users.FindSingleAsync(u =>
                u.RefreshToken == refreshToken &&
                u.RefreshTokenExpiryTime > DateTime.UtcNow);

            if (user == null)
            {
                throw new UnauthorizedException(ErrorMessages.InvalidRefreshToken);
            }

            // Generate new tokens
            var newRefreshToken = _jwtTokenGenerator.GenerateRefreshToken();
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _unitOfWork.SaveChangesAsync();

            // Update cache
            await _cache.SetAsync($"user_{user.Id}", user, TimeSpan.FromMinutes(5));
            await _cache.SetAsync($"user_email_{user.Email}", user, TimeSpan.FromMinutes(5));

            return new AuthResponse
            {
                Token = _jwtTokenGenerator.GenerateToken(user),
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                User = MapToUserResponse(user)
            };
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;

            await _unitOfWork.SaveChangesAsync();

            // Clear cache
            await _cache.RemoveAsync($"user_{userId}");
            await _cache.RemoveAsync($"user_email_{user.Email}");

            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, IChangePasswordRequest request)
        {
            var validationResult = await _changePasswordValidator.ValidateAsync((ChangePasswordRequest)request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            {
                throw new UnauthorizedException(ErrorMessages.CurrentPasswordIncorrect);
            }

            user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
            await _unitOfWork.SaveChangesAsync();

            // Update cache
            await _cache.SetAsync($"user_{user.Id}", user, TimeSpan.FromMinutes(5));
            await _cache.SetAsync($"user_email_{user.Email}", user, TimeSpan.FromMinutes(5));

            _logger.LogInformation("Password changed for user {UserId}", userId);

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(IForgotPasswordRequest request)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user == null)
            {
                // Return true even if user not found for security
                return true;
            }

            // Generate password reset token
            var resetToken = _jwtTokenGenerator.GenerateRefreshToken();

            // Store token in cache with expiry (10 minutes)
            await _cache.SetAsync($"reset_token_{request.Email}", resetToken, TimeSpan.FromMinutes(10));

            _logger.LogInformation("Password reset requested for: {Email}", request.Email);

            // TODO: Send email with reset token

            return true;
        }

        public async Task<bool> ResetPasswordAsync(IResetPasswordRequest request)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user == null)
            {
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            // Validate reset token from cache
            var storedToken = await _cache.GetAsync<string>($"reset_token_{request.Email}");
            if (storedToken != request.Token)
            {
                throw new UnauthorizedException("Invalid or expired reset token");
            }

            user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
            await _unitOfWork.SaveChangesAsync();

            // Remove used token
            await _cache.RemoveAsync($"reset_token_{request.Email}");

            // Update user cache
            await _cache.SetAsync($"user_{user.Id}", user, TimeSpan.FromMinutes(5));
            await _cache.SetAsync($"user_email_{user.Email}", user, TimeSpan.FromMinutes(5));

            _logger.LogInformation("Password reset for user {Email}", request.Email);

            return true;
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            return _jwtTokenGenerator.ValidateToken(token);
        }

        private static UserResponse MapToUserResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Gender = user.Gender,
                DateOfBirth =Convert.ToDateTime(user.DateOfBirth),
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt
            };
        }

      
    }
}
