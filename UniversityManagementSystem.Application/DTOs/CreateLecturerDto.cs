using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Application.DTOs
{
    public class CreateLecturerDto
    {
        [Required, StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = string.Empty;

        public Guid DepartmentId { get; set; }
    }
}
