using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.DTOs.Common.Interface
{
    public interface IPagedResponse<T>
    {
        IEnumerable<T> Data { get; set; }
        int PageNumber { get; set; }
        int PageSize { get; set; }
        int TotalPages { get; }
        int TotalCount { get; set; }
        bool HasPrevious { get; }
        bool HasNext { get; }
    }
}
