using UniversityManagementSystem.Application.DTOs;

namespace UniversityManagementSystem.Application.Interfaces
{
    public interface ILecturerService
    {
        Task<IEnumerable<LecturerDto>> GetAllAsync();
        Task<LecturerDto> CreateAsync(CreateLecturerDto dto);
    }
}