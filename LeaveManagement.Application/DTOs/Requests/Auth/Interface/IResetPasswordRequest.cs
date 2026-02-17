using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.DTOs.Requests.Auth.Interface
{
    public interface IResetPasswordRequest
    {
        string Email { get; set; }
        string Token { get; set; }
        string NewPassword { get; set; }
        string ConfirmPassword { get; set; }
    }
}
