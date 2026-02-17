using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.DTOs.Requests.Leave.Interface;

namespace LeaveManagement.Application.DTOs.Requests.Leave
{
    public class UpdateLeaveStatusRequest : IUpdateLeaveStatusRequest
    {
        public string Remarks { get; set; } = string.Empty;
    }
}
