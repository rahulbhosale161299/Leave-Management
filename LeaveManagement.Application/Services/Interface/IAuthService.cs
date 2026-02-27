using LeaveManagement.Application.DTOs.Requests.Auth.Interface;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.Services.Interface
{
    public interface IAuthService
    {
        Task<IAuthResponse> LoginAsync(ILoginRequest request);
        Task<IAuthResponse> RegisterAsync(IRegisterRequest request);
        Task<IAuthResponse> RefreshTokenAsync(string refreshToken);
        Task<bool> LogoutAsync(int userId);
        Task<bool> ChangePasswordAsync(int userId, IChangePasswordRequest request);
        Task<bool> ForgotPasswordAsync(IForgotPasswordRequest request);
        Task<bool> ResetPasswordAsync(IResetPasswordRequest request);
        Task<bool> ValidateTokenAsync(string token);
    }
}
