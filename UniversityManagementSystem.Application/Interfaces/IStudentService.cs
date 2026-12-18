using UniversityManagementSystem.Application.DTOs;

namespace UniversityManagementSystem.Application.Interfaces
{
    public interface IStudentService
    {
        Task<StudentDto?> GetByIdAsync(Guid id, Guid? departmentScope);
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<IEnumerable<StudentDto>> GetByDepartmentAsync(Guid departmentId);
        Task<StudentDto> CreateAsync(CreateStudentDto dto);
        Task UpdateAsync(Guid id, CreateStudentDto dto);
        Task DeleteAsync(Guid id);
    }
}