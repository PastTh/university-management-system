using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.Enums;
using UniversityManagementSystem.Domain.ValueObjects;

namespace UniversityManagementSystem.Application.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EnrollmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EnrollmentDto> EnrollAsync(Guid studentId, Guid courseId)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student not found.");
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId)
                ?? throw new KeyNotFoundException("Course not found.");

            // Loading this course's enrollments lets EF fill course.Enrollments,
            // which is what HasAvailableSlot() counts.
            var existing = (await _unitOfWork.Enrollments
                .FindAsync(e => e.CourseId == courseId)).ToList();
            // Make sure the course "sees" its enrollments, even if EF didn't fill the list itself.
            foreach (var e in existing)
            {
                if (!course.Enrollments.Contains(e))
                    course.Enrollments.Add(e);
            }

            if (existing.Any(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active))
                throw new InvalidOperationException("Student is already enrolled in this course.");

            if (!course.HasAvailableSlot())
                throw new InvalidOperationException("This course is full.");

            var enrollment = new Enrollment
            {
                Id = Guid.NewGuid(),
                StudentId = studentId,
                CourseId = courseId,
                EnrolledOn = DateTime.UtcNow,
                Status = EnrollmentStatus.Active,
                Semester = Semester.First,
                Session = new AcademicSession(DateTime.UtcNow.Year)
            };

            await _unitOfWork.Enrollments.AddAsync(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(enrollment, $"{student.FirstName} {student.LastName}", course.Title);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var enrollments = await _unitOfWork.Enrollments.GetAllAsync();
            var students = (await _unitOfWork.Students.GetAllAsync()).ToDictionary(s => s.Id);
            var courses = (await _unitOfWork.Courses.GetAllAsync()).ToDictionary(c => c.Id);

            return enrollments
                .Select(e => ToDto(
                    e,
                    students.TryGetValue(e.StudentId, out var student)
                        ? $"{student.FirstName} {student.LastName}"
                        : string.Empty,
                    courses.TryGetValue(e.CourseId, out var course) ? course.Title : string.Empty))
                .OrderBy(dto => dto.StudentName)
                .ToList();
        }
        public async Task<IEnumerable<EnrollmentDto>> GetByStudentAsync(Guid studentId)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student not found.");

            var enrollments = await _unitOfWork.Enrollments.FindAsync(e => e.StudentId == studentId);
            var courses = await _unitOfWork.Courses.GetAllAsync();
            var titles = courses.ToDictionary(c => c.Id, c => c.Title);
            var name = $"{student.FirstName} {student.LastName}";

            return enrollments.Select(e =>
                ToDto(e, name, titles.GetValueOrDefault(e.CourseId, string.Empty)));
        }

        public async Task CompleteAsync(Guid enrollmentId, Guid? departmentScope)
        {
            var enrollment = await GetScopedEnrollmentAsync(enrollmentId, departmentScope);

            enrollment.Complete();

            _unitOfWork.Enrollments.Update(enrollment);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RecordGradeAsync(Guid enrollmentId, GradeType grade, Guid? departmentScope)
        {
            var enrollment = await GetScopedEnrollmentAsync(enrollmentId, departmentScope);

            enrollment.SetGrade(grade); // throws unless the enrollment is Completed

            _unitOfWork.Enrollments.Update(enrollment);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task<Enrollment> GetScopedEnrollmentAsync(Guid enrollmentId, Guid? departmentScope)
        {
            var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(enrollmentId)
                ?? throw new KeyNotFoundException("Enrollment not found.");

            // null scope = Admin, no department restriction
            if (departmentScope.HasValue)
            {
                var course = await _unitOfWork.Courses.GetByIdAsync(enrollment.CourseId)
                    ?? throw new KeyNotFoundException("Course not found.");

                if (course.DepartmentId != departmentScope.Value)
                    throw new UnauthorizedAccessException("You can only manage enrollments in your own department.");
            }

            return enrollment;
        }
        private static EnrollmentDto ToDto(Enrollment e, string studentName, string courseTitle) => new()
        {
            Id = e.Id,
            StudentName = studentName,
            CourseTitle = courseTitle,
            Status = e.Status,
            Grade = e.Grade
        };
    }
}