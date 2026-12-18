using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Domain.Enums;

namespace UniversityManagementSystem.Application.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> EnrollAsync(Guid studentId, Guid courseId);
        Task<IEnumerable<EnrollmentDto>> GetByStudentAsync(Guid studentId);
        Task CompleteAsync(Guid enrollmentId, Guid? departmentScope);
        Task RecordGradeAsync(Guid enrollmentId, GradeType grade, Guid? departmentScope);
        Task<IEnumerable<EnrollmentDto>> GetAllAsync();
    }
}