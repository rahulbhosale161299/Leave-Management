using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Application.Validators.Interface
{
    public interface IValidator<in T>
    {
        Task<IValidationResult> ValidateAsync(T instance, CancellationToken cancellationToken = default);
    }

    public interface IValidationResult
    {
        bool IsValid { get; }
        IReadOnlyList<string> Errors { get; }
    }
}
