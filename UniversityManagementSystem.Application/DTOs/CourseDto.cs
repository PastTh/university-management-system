namespace UniversityManagementSystem.Application.DTOs
{
    public class CourseDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int CreditUnits { get; set; }
        public int MaxCapacity { get; set; }
        public Guid LecturerId { get; set; }
        public string LecturerName { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
    }
}