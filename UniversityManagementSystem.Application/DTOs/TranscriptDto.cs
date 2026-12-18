using UniversityManagementSystem.Domain.Enums;

namespace UniversityManagementSystem.Application.DTOs
{
    public class TranscriptDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string MatricNumber { get; set; } = string.Empty;
        public double Gpa { get; set; }
        public int TotalCreditUnits { get; set; }
        public List<TranscriptLineDto> Courses { get; set; } = new();
    }

    public class TranscriptLineDto
    {
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int CreditUnits { get; set; }
        public GradeType Grade { get; set; }
    }
}