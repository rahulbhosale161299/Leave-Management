using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.Shared.Constants
{
    public static class AppConstants
    {
        public const string AppName = "Leave Management System";
        public const string AppVersion = "v1";

        public static class Roles
        {
            public const string Admin = "Admin";
            public const string Manager = "Manager";
            public const string Employee = "Employee";
        }

        public static class Policies
        {
            public const string RequireAdmin = "RequireAdmin";
            public const string RequireManager = "RequireManager";
            public const string RequireEmployee = "RequireEmployee";
            public const string RequireAdminOrManager = "RequireAdminOrManager";
        }

        public static class CacheKeys
        {
            public const string AllUsers = "all_users";
            public const string AllLeaves = "all_leaves";
            public const string PendingLeaveCount = "pending_leave_count";
            public const string ApprovedLeaveCount = "approved_leave_count";

            public static string UserById(int id) => $"user_{id}";
            public static string UserByEmail(string email) => $"user_email_{email}";
            public static string LeavesByUser(int userId) => $"leaves_user_{userId}";
            public static string LeaveById(int id) => $"leave_{id}";
        }
    }
}

