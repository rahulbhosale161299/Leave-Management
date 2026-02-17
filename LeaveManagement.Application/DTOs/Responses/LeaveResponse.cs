using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.DTOs.Responses.Interface;
using LeaveManagement.Domain.Enums;

namespace LeaveManagement.Application.DTOs.Responses
{
    public class LeaveResponse : ILeaveResponse
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public LeaveType LeaveType { get; set; }
        public string LeaveTypeName => LeaveType.ToString();
        public LeaveStatus Status { get; set; }
        public string StatusName => Status.ToString();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? AdminRemarks { get; set; }
        public int? ApprovedBy { get; set; }
        public string? ApproverName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
