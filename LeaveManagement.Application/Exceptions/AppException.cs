using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveManagement.Application.Exceptions.Interface;

namespace LeaveManagement.Application.Exceptions
{
    public abstract class AppException : Exception, IAppException
    {
        protected AppException(string message) : base(message) { }
        protected AppException(string message, Exception innerException) : base(message, innerException) { }

        public abstract int StatusCode { get; }
        public virtual IReadOnlyList<string>? Errors => null;
    }

    public class BadRequestException : AppException
    {
        public BadRequestException(string message) : base(message) { }
        public override int StatusCode => 400;
    }

    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message) : base(message) { }
        public override int StatusCode => 401;
    }

    public class ForbiddenException : AppException
    {
        public ForbiddenException(string message) : base(message) { }
        public override int StatusCode => 403;
    }

    public class NotFoundException : AppException
    {
        public NotFoundException(string message) : base(message) { }
        public override int StatusCode => 404;
    }

    public class ConflictException : AppException
    {
        public ConflictException(string message) : base(message) { }
        public override int StatusCode => 409;
    }

    public class ValidationException : AppException
    {
        public ValidationException(string message) : base(message) { }
        public ValidationException(IEnumerable<string> errors) : base("Validation failed")
        {
            _errors = errors.ToList();
        }

        private readonly List<string>? _errors;
        public override IReadOnlyList<string>? Errors => _errors;
        public override int StatusCode => 422;
    }
}
