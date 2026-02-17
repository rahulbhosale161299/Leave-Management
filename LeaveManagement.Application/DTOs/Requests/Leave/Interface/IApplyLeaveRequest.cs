using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Domain.Enums;

namespace LeaveManagement.Application.DTOs.Requests.Leave.Interface
{
    public interface IApplyLeaveRequest
    {
        LeaveType LeaveType { get; set; }
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }
        string Reason { get; set; }
    }
}
