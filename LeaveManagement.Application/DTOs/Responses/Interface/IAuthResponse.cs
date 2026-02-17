using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.DTOs.Responses.Interface
{
    public interface IAuthResponse
    {
        string Token { get; set; }
        string RefreshToken { get; set; }
        DateTime ExpiresAt { get; set; }
        IUserResponse User { get; set; }
    }
}
