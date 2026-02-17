using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.DTOs.Requests.Leave.Interface;
using LeaveManagement.Domain.Enums;

namespace LeaveManagement.Application.DTOs.Requests.Leave
{
    public class ApplyLeaveRequest : IApplyLeaveRequest
    {
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
