using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Application.DTOs
{
    public class CreateCourseDto
    {
        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Range(1, 10)]
        public int CreditUnits { get; set; }

        [Range(1, 1000)]
        public int MaxCapacity { get; set; }

        public Guid LecturerId { get; set; }
        public Guid DepartmentId { get; set; }
    }
}