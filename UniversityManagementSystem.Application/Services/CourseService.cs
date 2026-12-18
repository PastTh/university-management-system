using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.Enums;

namespace UniversityManagementSystem.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseDto?> GetByIdAsync(Guid id, Guid? departmentScope)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);
            if (course == null) return null;

            EnsureInScope(course, departmentScope);

            var names = await GetLecturerNamesAsync();
            return ToDto(course, names);
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _unitOfWork.Courses.GetAllAsync();
            var names = await GetLecturerNamesAsync();
            return courses.Select(c => ToDto(c, names));
        }

        public async Task<IEnumerable<CourseDto>> GetByLecturerAsync(Guid lecturerId)
        {
            var courses = await _unitOfWork.Courses.FindAsync(c => c.LecturerId == lecturerId);
            var names = await GetLecturerNamesAsync();
            return courses.Select(c => ToDto(c, names));
        }

        public async Task<IEnumerable<CourseDto>> GetByDepartmentAsync(Guid departmentId)
        {
            var courses = await _unitOfWork.Courses.FindAsync(c => c.DepartmentId == departmentId);
            var names = await GetLecturerNamesAsync();
            return courses.Select(c => ToDto(c, names));
        }

        public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
        {
            var lecturer = await _unitOfWork.Lecturers.GetByIdAsync(dto.LecturerId)
                ?? throw new KeyNotFoundException("Lecturer not found.");

            var duplicates = await _unitOfWork.Courses.FindAsync(c => c.Code == dto.Code);
            if (duplicates.Any())
                throw new InvalidOperationException("A course with this code already exists.");

            var course = new Course
            {
                Id = Guid.NewGuid(),
                Code = dto.Code,
                Title = dto.Title,
                CreditUnits = dto.CreditUnits,
                MaxCapacity = dto.MaxCapacity,
                LecturerId = dto.LecturerId,
                DepartmentId = dto.DepartmentId
            };

            await _unitOfWork.Courses.AddAsync(course);
            await _unitOfWork.SaveChangesAsync();

            var names = new Dictionary<Guid, string>
            {
                [lecturer.Id] = $"{lecturer.FirstName} {lecturer.LastName}"
            };
            return ToDto(course, names);
        }

        public async Task UpdateAsync(Guid id, CreateCourseDto dto)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Course not found.");

            _ = await _unitOfWork.Lecturers.GetByIdAsync(dto.LecturerId)
                ?? throw new KeyNotFoundException("Lecturer not found.");

            var duplicates = await _unitOfWork.Courses.FindAsync(c => c.Code == dto.Code && c.Id != id);
            if (duplicates.Any())
                throw new InvalidOperationException("A course with this code already exists.");

            var activeEnrollments = await _unitOfWork.Enrollments.FindAsync(e =>
                e.CourseId == id && e.Status == EnrollmentStatus.Active);

            if (dto.MaxCapacity < activeEnrollments.Count())
                throw new InvalidOperationException(
                    "Capacity cannot be lower than the number of active enrollments.");

            course.Code = dto.Code;
            course.Title = dto.Title;
            course.CreditUnits = dto.CreditUnits;
            course.MaxCapacity = dto.MaxCapacity;
            course.LecturerId = dto.LecturerId;
            course.DepartmentId = dto.DepartmentId;

            _unitOfWork.Courses.Update(course);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<RosterEntryDto>> GetRosterAsync(Guid courseId, Guid? departmentScope)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId)
                ?? throw new KeyNotFoundException("Course not found.");

            EnsureInScope(course, departmentScope);

            var enrollments = await _unitOfWork.Enrollments.FindAsync(e =>
                e.CourseId == courseId && e.Status != EnrollmentStatus.Dropped);

            var students = (await _unitOfWork.Students.GetAllAsync()).ToDictionary(s => s.Id);


            return enrollments
                .Where(e => students.ContainsKey(e.StudentId))
                .Select(e => new RosterEntryDto
                {
                    Id = e.Id,
                    StudentName = $"{students[e.StudentId].FirstName} {students[e.StudentId].LastName}",
                    MatricNumber = students[e.StudentId].MatricNumber,
                    Status = e.Status,
                    Grade = e.Grade
                })
                .OrderBy(r => r.StudentName)
                .ToList();
        }

        // null scope = Admin, no department restriction
        private static void EnsureInScope(Course course, Guid? departmentScope)
        {
            if (departmentScope.HasValue && course.DepartmentId != departmentScope.Value)
                throw new UnauthorizedAccessException("You can only view courses in your own department.");
        }

        private async Task<Dictionary<Guid, string>> GetLecturerNamesAsync()
        {
            var lecturers = await _unitOfWork.Lecturers.GetAllAsync();
            return lecturers.ToDictionary(l => l.Id, l => $"{l.FirstName} {l.LastName}");
        }

        private static CourseDto ToDto(Course c, Dictionary<Guid, string> names) => new()
        {
            Id = c.Id,
            Code = c.Code,
            Title = c.Title,
            CreditUnits = c.CreditUnits,
            MaxCapacity = c.MaxCapacity,
            LecturerId = c.LecturerId,
            LecturerName = names.TryGetValue(c.LecturerId, out var name) ? name : string.Empty,
            DepartmentId = c.DepartmentId
        };
    }
}