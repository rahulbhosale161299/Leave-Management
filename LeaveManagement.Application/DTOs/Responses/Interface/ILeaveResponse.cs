using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Domain.Enums;

namespace LeaveManagement.Application.DTOs.Responses.Interface
{
    public interface ILeaveResponse
    {
        int Id { get; set; }
        int EmployeeId { get; set; }
        string EmployeeName { get; set; }
        LeaveType LeaveType { get; set; }
        string LeaveTypeName { get; }
        LeaveStatus Status { get; set; }
        string StatusName { get; }
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }
        int TotalDays { get; set; }
        string Reason { get; set; }
        string? AdminRemarks { get; set; }
        int? ApprovedBy { get; set; }
        string? ApproverName { get; set; }
        DateTime? ApprovedAt { get; set; }
        DateTime CreatedAt { get; set; }
    }
}
