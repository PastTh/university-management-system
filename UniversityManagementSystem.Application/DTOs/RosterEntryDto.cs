using UniversityManagementSystem.Domain.Enums;

namespace UniversityManagementSystem.Application.DTOs
{
    public class RosterEntryDto
    {
        public Guid Id { get; set; }   // the enrollment's id, used by the Complete and Grade buttons
        public string StudentName { get; set; } = string.Empty;
        public string MatricNumber { get; set; } = string.Empty;
        public EnrollmentStatus Status { get; set; }
        public GradeType? Grade { get; set; }
    }
}