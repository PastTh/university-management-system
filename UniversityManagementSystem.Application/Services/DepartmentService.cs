using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Entities;

namespace UniversityManagementSystem.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            var departments = await _unitOfWork.Departments.GetAllAsync();

            return departments
                .OrderBy(d => d.Name)
                .Select(ToDto)
                .ToList();
        }

        public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
        {
            var name = dto.Name.Trim();
            await EnsureNameIsFreeAsync(name, null);

            var department = new Department { Id = Guid.NewGuid(), Name = name };

            await _unitOfWork.Departments.AddAsync(department);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(department);
        }

        public async Task RenameAsync(Guid id, CreateDepartmentDto dto)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Department not found.");

            var name = dto.Name.Trim();
            await EnsureNameIsFreeAsync(name, id);

            department.Name = name;

            _unitOfWork.Departments.Update(department);
            await _unitOfWork.SaveChangesAsync();
        }

        // A department can keep its own name (e.g. fixing the capital letters),
        // but it can't take another department's name.
        private async Task EnsureNameIsFreeAsync(string name, Guid? ignoreId)
        {
            var matches = await _unitOfWork.Departments.FindAsync(d => d.Name == name);

            if (matches.Any(d => d.Id != ignoreId))
                throw new InvalidOperationException("A department with this name already exists.");
        }

        private static DepartmentDto ToDto(Department d) => new()
        {
            Id = d.Id,
            Name = d.Name
        };
    }
}