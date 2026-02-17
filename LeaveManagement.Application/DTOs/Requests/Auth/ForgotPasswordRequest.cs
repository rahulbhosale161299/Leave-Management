using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.DTOs.Requests.Auth.Interface;

namespace LeaveManagement.Application.DTOs.Requests.Auth
{
    public class ForgotPasswordRequest : IForgotPasswordRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
