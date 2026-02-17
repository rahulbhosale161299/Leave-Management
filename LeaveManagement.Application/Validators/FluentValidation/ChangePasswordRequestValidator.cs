using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using LeaveManagement.Application.DTOs.Requests.Auth;
using LeaveManagement.Application.Validators.Interface;

namespace LeaveManagement.Application.Validators.FluentValidation
{
    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>, Interface.IValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required")
                .MinimumLength(8).WithMessage("New password must be at least 8 characters")
                .MaximumLength(50).WithMessage("New password must not exceed 50 characters")
                .Matches("[A-Z]").WithMessage("New password must contain at least one uppercase letter")
                .Matches("[a-z]").WithMessage("New password must contain at least one lowercase letter")
                .Matches("[0-9]").WithMessage("New password must contain at least one number")
                .Matches("[^a-zA-Z0-9]").WithMessage("New password must contain at least one special character");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required")
                .Equal(x => x.NewPassword).WithMessage("Passwords do not match");
        }

        async Task<IValidationResult> Interface.IValidator<ChangePasswordRequest>.ValidateAsync(ChangePasswordRequest instance, CancellationToken cancellationToken)
        {
            var result = await ValidateAsync(instance, cancellationToken);

            if (result.IsValid)
                return new ValidationResult();

            var errors = result.Errors.Select(e => e.ErrorMessage).ToArray();
            return new ValidationResult(errors);
        }
    }
}