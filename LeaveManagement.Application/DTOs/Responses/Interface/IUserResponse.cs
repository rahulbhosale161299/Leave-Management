using LeaveManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        [DataType(DataType.Date)]
        DateTime? DateOfBirth { get; set; }
        UserRole Role { get; set; }
        bool IsActive { get; set; }
        DateTime CreatedAt { get; set; }
        DateTime? LastLoginAt { get; set; }
    }
}
