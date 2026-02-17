using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LeaveManagement.Application.Exceptions;
using LeaveManagement.Shared.Constants;

namespace LeaveManagement.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)
                ?? principal.FindFirst("userId")
                ?? principal.FindFirst(JwtRegisteredClaimNames.Sub);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                throw new UnauthorizedException("User not found in token");
            }

            return userId;
        }

        public static string GetUserEmail(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Email)?.Value
                ?? principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value
                ?? string.Empty;
        }

        public static string GetUserRole(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        public static string GetUserName(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }

        public static bool IsInRole(this ClaimsPrincipal principal, string role)
        {
            return principal.IsInRole(role);
        }

        public static bool IsAdmin(this ClaimsPrincipal principal)
        {
            return principal.IsInRole(AppConstants.Roles.Admin);
        }

        public static bool IsManager(this ClaimsPrincipal principal)
        {
            return principal.IsInRole(AppConstants.Roles.Manager);
        }

        public static bool IsEmployee(this ClaimsPrincipal principal)
        {
            return principal.IsInRole(AppConstants.Roles.Employee);
        }
    }
}
