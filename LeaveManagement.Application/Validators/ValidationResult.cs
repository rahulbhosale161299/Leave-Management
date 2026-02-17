using System;
using System.Collections.Generic;
using System.Linq;
using LeaveManagement.Application.Validators.Interface;

namespace LeaveManagement.Application.Validators
{
    public class ValidationResult : IValidationResult
    {
        public ValidationResult()
        {
            Errors = Array.Empty<string>();
        }

        public ValidationResult(IEnumerable<string> errors)
        {
            Errors = errors?.ToList().AsReadOnly() ?? Array.Empty<string>().AsReadOnly();
        }

        public bool IsValid => Errors.Count == 0;
        public IReadOnlyList<string> Errors { get; }

        public static ValidationResult Success() => new();

        public static ValidationResult Failure(params string[] errors) => new(errors);
    }
}