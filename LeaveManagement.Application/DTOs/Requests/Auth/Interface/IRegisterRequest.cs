using LeaveManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        [DataType(DataType.Date)]
        DateTime? DateOfBirth { get; set; }
    }
}
