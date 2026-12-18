using UniversityManagementSystem.Application.DTOs;

namespace UniversityManagementSystem.Application.Interfaces
{
    public interface ICourseService
    {
        Task<CourseDto?> GetByIdAsync(Guid id, Guid? departmentScope);
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<IEnumerable<CourseDto>> GetByLecturerAsync(Guid lecturerId);
        Task<IEnumerable<CourseDto>> GetByDepartmentAsync(Guid departmentId);
        Task<CourseDto> CreateAsync(CreateCourseDto dto);
        Task UpdateAsync(Guid id, CreateCourseDto dto);
        Task<IEnumerable<RosterEntryDto>> GetRosterAsync(Guid courseId, Guid? departmentScope);
    }
}