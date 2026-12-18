using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Application.DTOs
{
    public class CreateLoginRequestDto
    {
        [Required]
        public string Role { get; set; } = string.Empty;   // "Student" or "Lecturer"

        public Guid PersonId { get; set; }
    }
}