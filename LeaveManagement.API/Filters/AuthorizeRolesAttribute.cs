using LeaveManagement.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using static LeaveManagement.Shared.Constants.AppConstants;

namespace LeaveManagement.API.Filters
{
    public class AuthorizeRolesAttribute : AuthorizeAttribute
    {
        public AuthorizeRolesAttribute(params string[] roles)
        {
            Roles = string.Join(",", roles);
        }
    }

    public class AuthorizeAdminAttribute : AuthorizeRolesAttribute
    {
        public AuthorizeAdminAttribute() : base(AppConstants.Roles.Admin) { }
    }

    public class AuthorizeManagerAttribute : AuthorizeRolesAttribute
    {
        public AuthorizeManagerAttribute() : base(AppConstants.Roles.Manager) { }
    }

    public class AuthorizeAdminOrManagerAttribute : AuthorizeRolesAttribute
    {
        public AuthorizeAdminOrManagerAttribute() : base(AppConstants.Roles.Admin, AppConstants.Roles.Manager) { }
    }

    public class AuthorizeEmployeeAttribute : AuthorizeRolesAttribute
    {
        public AuthorizeEmployeeAttribute() : base(AppConstants.Roles.Employee) { }
    }
}
