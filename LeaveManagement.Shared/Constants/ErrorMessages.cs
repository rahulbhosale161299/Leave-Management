using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Shared.Constants
{
    public static class ErrorMessages
    {
        public const string Unauthorized = "You are not authorized to perform this action";
        public const string InvalidCredentials = "Invalid email or password";
        public const string AccountDeactivated = "Your account has been deactivated";
        public const string EmailAlreadyExists = "Email already registered";
        public const string UserNotFound = "User not found";
        public const string LeaveNotFound = "Leave request not found";
        public const string InvalidDateRange = "Start date cannot be after end date";
        public const string PastDateNotAllowed = "Cannot apply for leave in the past";
        public const string OverlappingLeave = "Leave request overlaps with existing leave";
        public const string InvalidRefreshToken = "Invalid refresh token";
        public const string CurrentPasswordIncorrect = "Current password is incorrect";
        public const string LeaveNotPending = "Leave request is not in pending state";
        public const string CannotCancelLeave = "Cannot cancel leave in current status";
    }
}
