using System.Security.Claims;
using UniversityManagementSystem.Domain.Constants;

namespace UniversityManagementSystem.Web.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Admin = no restriction (null). Everyone else is limited to the
        // department on their token. No department on the token = matches nothing.
        public static Guid? GetDepartmentScope(this ClaimsPrincipal user)
        {
            if (user.IsInRole(Roles.Admin)) return null;

            var claim = user.FindFirst("departmentId")?.Value;
            return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
        }
    }
}