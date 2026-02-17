using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.DTOs.Requests.Auth.Interface
{
    public interface ILoginRequest
    {
        string Email { get; set; }
        string Password { get; set; }
    }
}
