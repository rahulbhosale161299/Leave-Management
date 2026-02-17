using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.DTOs.Common.Interface
{
    public interface IApiResponse
    {
        bool Success { get; set; }
        string? Message { get; set; }
        List<string>? Errors { get; set; }
        DateTime Timestamp { get; set; }
    }

    public interface IApiResponse<T> : IApiResponse
    {
        T? Data { get; set; }
    }
}
