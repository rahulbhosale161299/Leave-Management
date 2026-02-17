using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.DTOs.Requests.Auth.Interface;

namespace LeaveManagement.Application.DTOs.Requests.Auth
{
    public class LoginRequest : ILoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
