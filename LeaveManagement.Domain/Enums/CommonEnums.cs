using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Domain.Enums
{
    public enum UserRole
    {
        Admin = 1,
        Manager = 2,
        Employee = 3
    }

    public enum LeaveType
    {
        Annual = 1,
        Sick = 2,
        Casual = 3,
        Maternity = 4,
        Paternity = 5,
        Unpaid = 6
    }

    public enum LeaveStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Cancelled = 4
    }

    public enum Gender
    {
        Male = 1,
        Female = 2,
        Other = 3
    }
}
