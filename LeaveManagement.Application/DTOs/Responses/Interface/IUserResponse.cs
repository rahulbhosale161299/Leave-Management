using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Domain.Enums;

namespace LeaveManagement.Application.DTOs.Responses.Interface
{
    public interface IUserResponse
    {
        int Id { get; set; }
        string Email { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string FullName { get; }
        string? PhoneNumber { get; set; }
        Gender? Gender { get; set; }
        DateTime? DateOfBirth { get; set; }
        UserRole Role { get; set; }
        bool IsActive { get; set; }
        DateTime CreatedAt { get; set; }
        DateTime? LastLoginAt { get; set; }
    }
}
