using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using LeaveManagement.Application.DTOs.Requests.Auth;
using LeaveManagement.Application.Validators.Interface;

namespace LeaveManagement.Application.Validators.FluentValidation
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>, Interface.IValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters")
                .MaximumLength(50).WithMessage("Password must not exceed 50 characters");
        }

        async Task<IValidationResult> Interface.IValidator<LoginRequest>.ValidateAsync(LoginRequest instance, CancellationToken cancellationToken)
        {
            var result = await ValidateAsync(instance, cancellationToken);

            if (result.IsValid)
                return new ValidationResult();

            var errors = result.Errors.Select(e => e.ErrorMessage).ToArray();
            return new ValidationResult(errors);
        }
    }
}