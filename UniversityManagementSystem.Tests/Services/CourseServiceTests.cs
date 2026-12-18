using System.Linq.Expressions;
using Moq;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Application.Services;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.Enums;
using Xunit;

namespace UniversityManagementSystem.Tests.Services
{
    public class CourseServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IRepository<Course>> _courses = new();
        private readonly Mock<IRepository<Lecturer>> _lecturers = new();
        private readonly Mock<IRepository<Enrollment>> _enrollments = new();
        private readonly Mock<IRepository<Student>> _students = new();
        private readonly CourseService _service;

        public CourseServiceTests()
        {
            _uow.Setup(u => u.Courses).Returns(_courses.Object);
            _uow.Setup(u => u.Lecturers).Returns(_lecturers.Object);
            _uow.Setup(u => u.Enrollments).Returns(_enrollments.Object);
            _uow.Setup(u => u.Students).Returns(_students.Object);
            _lecturers.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Lecturer>());

            _service = new CourseService(_uow.Object);
        }

        [Fact]
        public async Task CreateAsync_Throws_WhenCodeAlreadyExists()
        {
            var lecturer = new Lecturer { Id = Guid.NewGuid(), FirstName = "Test", LastName = "Lecturer" };
            _lecturers.Setup(r => r.GetByIdAsync(lecturer.Id)).ReturnsAsync(lecturer);
            _courses
                .Setup(r => r.FindAsync(It.IsAny<Expression<Func<Course, bool>>>()))
                .ReturnsAsync(new List<Course> { new() { Code = "CSC101" } });

            var dto = new CreateCourseDto
            {
                Code = "CSC101",
                Title = "Intro",
                CreditUnits = 3,
                MaxCapacity = 30,
                LecturerId = lecturer.Id,
                DepartmentId = Guid.NewGuid()
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));
        }

        [Fact]
        public async Task GetByIdAsync_Throws_WhenCourseIsInAnotherDepartment()
        {
            var course = new Course { Id = Guid.NewGuid(), DepartmentId = Guid.NewGuid() };
            _courses.Setup(r => r.GetByIdAsync(course.Id)).ReturnsAsync(course);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _service.GetByIdAsync(course.Id, Guid.NewGuid()));
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsCourse_WhenInOwnDepartment()
        {
            var departmentId = Guid.NewGuid();
            var course = new Course { Id = Guid.NewGuid(), Code = "CSC101", DepartmentId = departmentId };
            _courses.Setup(r => r.GetByIdAsync(course.Id)).ReturnsAsync(course);

            var result = await _service.GetByIdAsync(course.Id, departmentId);

            Assert.NotNull(result);
            Assert.Equal("CSC101", result!.Code);
        }
        private void ArrangeUpdate(Guid courseId, int activeEnrollments)
        {
            _courses.Setup(r => r.GetByIdAsync(courseId))
                .ReturnsAsync(new Course { Id = courseId, MaxCapacity = 30 });
            _lecturers.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Lecturer { Id = Guid.NewGuid() });
            _courses.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Course, bool>>>()))
                .ReturnsAsync(new List<Course>());
            _enrollments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Enrollment, bool>>>()))
                .ReturnsAsync(Enumerable.Range(0, activeEnrollments)
                    .Select(_ => new Enrollment { Status = EnrollmentStatus.Active })
                    .ToList());
        }

        private static CreateCourseDto UpdateDto(int capacity) => new()
        {
            Code = "CSC101",
            Title = "Intro",
            CreditUnits = 3,
            MaxCapacity = capacity,
            LecturerId = Guid.NewGuid(),
            DepartmentId = Guid.NewGuid()
        };

        [Fact]
        public async Task UpdateAsync_Throws_WhenCapacityIsBelowActiveEnrollments()
        {
            var courseId = Guid.NewGuid();
            ArrangeUpdate(courseId, 3);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateAsync(courseId, UpdateDto(2)));
        }

        [Fact]
        public async Task UpdateAsync_Succeeds_WhenCapacityEqualsActiveEnrollments()
        {
            var courseId = Guid.NewGuid();
            ArrangeUpdate(courseId, 3);

            await _service.UpdateAsync(courseId, UpdateDto(3));

            _courses.Verify(r => r.Update(It.IsAny<Course>()), Times.Once);
        }
        [Fact]
        public async Task GetRosterAsync_Throws_WhenCourseIsInAnotherDepartment()
        {
            var course = new Course { Id = Guid.NewGuid(), DepartmentId = Guid.NewGuid() };
            _courses.Setup(r => r.GetByIdAsync(course.Id)).ReturnsAsync(course);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _service.GetRosterAsync(course.Id, Guid.NewGuid()));
        }

        [Fact]
        public async Task GetRosterAsync_ReturnsEnrollmentIdAndStudentDetails()
        {
            var departmentId = Guid.NewGuid();
            var course = new Course { Id = Guid.NewGuid(), DepartmentId = departmentId };
            var student = new Student
            {
                Id = Guid.NewGuid(),
                FirstName = "Ada",
                LastName = "Obi",
                MatricNumber = "UMS/2026/002"
            };
            var enrollment = new Enrollment
            {
                Id = Guid.NewGuid(),
                StudentId = student.Id,
                CourseId = course.Id,
                Status = EnrollmentStatus.Active
            };

            _courses.Setup(r => r.GetByIdAsync(course.Id)).ReturnsAsync(course);
            _enrollments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Enrollment, bool>>>()))
                .ReturnsAsync(new List<Enrollment> { enrollment });
            _students.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Student> { student });

            var result = (await _service.GetRosterAsync(course.Id, departmentId)).ToList();

            Assert.Single(result);
            Assert.Equal(enrollment.Id, result[0].Id);
            Assert.Equal("Ada Obi", result[0].StudentName);
        }
    }
}