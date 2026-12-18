using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Entities;

namespace UniversityManagementSystem.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id, Guid? departmentScope)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return null;

            // null scope = Admin, no department restriction
            if (departmentScope.HasValue && student.DepartmentId != departmentScope.Value)
                throw new UnauthorizedAccessException("You can only view students in your own department.");

            return ToDto(student);
        }

        public async Task<IEnumerable<StudentDto>> GetByDepartmentAsync(Guid departmentId)
        {
            var students = await _unitOfWork.Students.FindAsync(s => s.DepartmentId == departmentId);
            return students.Select(ToDto);
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await _unitOfWork.Students.GetAllAsync();
            return students.Select(ToDto);
        }

        public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
        {
            await EnsureDepartmentExistsAsync(dto.DepartmentId);
            await EnsureEmailIsFreeAsync(dto.Email, null);

            // Count + 1 breaks once a student is deleted, so skip any number already taken.
            var taken = (await _unitOfWork.Students.GetAllAsync())
                .Select(s => s.MatricNumber)
                .ToHashSet();

            var number = taken.Count + 1;
            string matricNumber;
            do
            {
                matricNumber = $"UMS/{DateTime.UtcNow.Year}/{number:000}";
                number++;
            }
            while (taken.Contains(matricNumber));

            var student = new Student
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DepartmentId = dto.DepartmentId,
                MatricNumber = matricNumber,
                EnrollmentDate = DateTime.UtcNow
            };

            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(student);
        }

        public async Task UpdateAsync(Guid id, CreateStudentDto dto)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Student not found.");

            await EnsureDepartmentExistsAsync(dto.DepartmentId);
            await EnsureEmailIsFreeAsync(dto.Email, id);

            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.Email = dto.Email;
            student.DepartmentId = dto.DepartmentId;

            _unitOfWork.Students.Update(student);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Student not found.");

            var enrollments = await _unitOfWork.Enrollments.FindAsync(e => e.StudentId == id);
            if (enrollments.Any())
                throw new InvalidOperationException("Cannot delete a student who has enrollments.");

            _unitOfWork.Students.Delete(student);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task EnsureDepartmentExistsAsync(Guid departmentId)
        {
            _ = await _unitOfWork.Departments.GetByIdAsync(departmentId)
                ?? throw new KeyNotFoundException("Department not found.");
        }

        private async Task EnsureEmailIsFreeAsync(string email, Guid? ignoreStudentId)
        {
            var matches = await _unitOfWork.Students.FindAsync(s => s.Email == email);

            if (matches.Any(s => s.Id != ignoreStudentId))
                throw new InvalidOperationException("A student with this email already exists.");
        }

        private static StudentDto ToDto(Student s) => new()
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Email = s.Email,
            MatricNumber = s.MatricNumber,
            DepartmentId = s.DepartmentId
        };
    }
}