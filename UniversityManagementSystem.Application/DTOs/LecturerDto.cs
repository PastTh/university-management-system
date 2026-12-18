namespace UniversityManagementSystem.Application.DTOs
{
    public class LecturerDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
    }
}