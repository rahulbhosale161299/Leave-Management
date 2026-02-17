using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using LeaveManagement.Application.DTOs.Requests.Leave;
using LeaveManagement.Application.Validators.Interface;

namespace LeaveManagement.Application.Validators.FluentValidation
{
    public class ApplyLeaveRequestValidator : AbstractValidator<ApplyLeaveRequest>, Interface.IValidator<ApplyLeaveRequest>
    {
        public ApplyLeaveRequestValidator()
        {
            RuleFor(x => x.LeaveType)
                .IsInEnum().WithMessage("Invalid leave type");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Start date is required")
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Start date cannot be in the past");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("End date is required")
                .GreaterThanOrEqualTo(x => x.StartDate).WithMessage("End date must be after or equal to start date");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required")
                .MinimumLength(10).WithMessage("Reason must be at least 10 characters")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");

            RuleFor(x => x)
                .Must(x => (x.EndDate - x.StartDate).Days < 30)
                .WithMessage("Leave duration cannot exceed 30 days")
                .When(x => x.StartDate <= x.EndDate);
        }

        async Task<IValidationResult> Interface.IValidator<ApplyLeaveRequest>.ValidateAsync(ApplyLeaveRequest instance, CancellationToken cancellationToken)
        {
            var result = await ValidateAsync(instance, cancellationToken);

            if (result.IsValid)
                return new ValidationResult();

            var errors = result.Errors.Select(e => e.ErrorMessage).ToArray();
            return new ValidationResult(errors);
        }
    }
}