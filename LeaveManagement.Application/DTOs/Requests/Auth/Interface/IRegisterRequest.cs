using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Domain.Enums;

namespace LeaveManagement.Application.DTOs.Requests.Auth.Interface
{
    public interface IRegisterRequest
    {
        string Email { get; set; }
        string Password { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string? PhoneNumber { get; set; }
        Gender? Gender { get; set; }
        DateTime? DateOfBirth { get; set; }
    }
}
