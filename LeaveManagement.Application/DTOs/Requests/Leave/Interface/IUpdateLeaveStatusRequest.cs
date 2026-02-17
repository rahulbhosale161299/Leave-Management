using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.DTOs.Requests.Leave.Interface
{
    public interface IUpdateLeaveStatusRequest
    {
        string Remarks { get; set; }
    }
}
