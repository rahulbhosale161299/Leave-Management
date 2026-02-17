using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LeaveManagement.Application.Validators.Interface;

namespace LeaveManagement.Application.Validators.FluentValidation
{
    public class FluentValidationAdapter<T> : Interface.IValidator<T>
    {
        private readonly global::FluentValidation.IValidator<T> _validator;

        public FluentValidationAdapter(global::FluentValidation.IValidator<T> validator)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public async Task<IValidationResult> ValidateAsync(
            T instance,
            CancellationToken cancellationToken = default)
        {
            var result = await _validator.ValidateAsync(instance, cancellationToken);

            if (result.IsValid)
            {
                return new ValidationResult();
            }

            var errors = result.Errors
                               .Select(e => e.ErrorMessage)
                               .ToArray();

            return new ValidationResult(errors);
        }
    }
}
