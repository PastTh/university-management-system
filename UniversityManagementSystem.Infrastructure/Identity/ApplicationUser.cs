using Microsoft.AspNetCore.Identity;

namespace UniversityManagementSystem.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public Guid? DepartmentId { get; set; }
        public Guid? StudentId { get; set; }
        public Guid? LecturerId { get; set; }
        public bool MustChangePassword { get; set; }
    }
}