using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Entities;

namespace UniversityManagementSystem.Application.Services
{
    public class LecturerService : ILecturerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LecturerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<LecturerDto>> GetAllAsync()
        {
            var lecturers = await _unitOfWork.Lecturers.GetAllAsync();

            return lecturers
                .OrderBy(l => l.LastName)
                .ThenBy(l => l.FirstName)
                .Select(ToDto)
                .ToList();
        }

        public async Task<LecturerDto> CreateAsync(CreateLecturerDto dto)
        {
            _ = await _unitOfWork.Departments.GetByIdAsync(dto.DepartmentId)
                ?? throw new KeyNotFoundException("Department not found.");

            var sameEmail = await _unitOfWork.Lecturers.FindAsync(l => l.Email == dto.Email);
            if (sameEmail.Any())
                throw new InvalidOperationException("A lecturer with this email already exists.");

            var lecturer = new Lecturer
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DepartmentId = dto.DepartmentId
            };

            await _unitOfWork.Lecturers.AddAsync(lecturer);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(lecturer);
        }

        private static LecturerDto ToDto(Lecturer l) => new()
        {
            Id = l.Id,
            FullName = $"{l.FirstName} {l.LastName}",
            Email = l.Email,
            DepartmentId = l.DepartmentId
        };
    }
}