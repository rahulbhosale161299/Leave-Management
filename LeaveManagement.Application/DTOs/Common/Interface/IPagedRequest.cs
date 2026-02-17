using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.DTOs.Common.Interface
{
    public interface IPagedRequest
    {
        int PageNumber { get; set; }
        int PageSize { get; set; }
        string? SearchTerm { get; set; }
        string? SortBy { get; set; }
        bool SortAscending { get; set; }
    }
}
