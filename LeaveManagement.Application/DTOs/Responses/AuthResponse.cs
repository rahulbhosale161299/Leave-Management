using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.DTOs.Responses.Interface;

namespace LeaveManagement.Application.DTOs.Responses
{
    public class AuthResponse : IAuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public IUserResponse User { get; set; } = null!;
    }
}
