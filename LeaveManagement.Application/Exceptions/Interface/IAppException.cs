using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.Exceptions.Interface
{
    public interface IAppException
    {
        int StatusCode { get; }
        string Message { get; }
        IReadOnlyList<string>? Errors { get; }
    }
}
