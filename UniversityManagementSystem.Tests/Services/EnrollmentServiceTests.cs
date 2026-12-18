using System.Linq.Expressions;
using Moq;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Application.Services;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.Enums;
using Xunit;

namespace UniversityManagementSystem.Tests.Services
{
    public class EnrollmentServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IRepository<Student>> _students = new();
        private readonly Mock<IRepository<Course>> _courses = new();
        private readonly Mock<IRepository<Enrollment>> _enrollments = new();
        private readonly EnrollmentService _service;

        public EnrollmentServiceTests()
        {
            _uow.Setup(u => u.Students).Returns(_students.Object);
            _uow.Setup(u => u.Courses).Returns(_courses.Object);
            _uow.Setup(u => u.Enrollments).Returns(_enrollments.Object);
            _service = new EnrollmentService(_uow.Object);
        }

        private void Arrange(Student student, Course course, List<Enrollment> existing)
        {
            _students.Setup(r => r.GetByIdAsync(student.Id)).ReturnsAsync(student);
            _courses.Setup(r => r.GetByIdAsync(course.Id)).ReturnsAsync(course);
            _enrollments
                .Setup(r => r.FindAsync(It.IsAny<Expression<Func<Enrollment, bool>>>()))
                .ReturnsAsync(existing);
        }

        private static Student NewStudent() =>
            new() { Id = Guid.NewGuid(), FirstName = "Ada", LastName = "Obi" };

        private static Course NewCourse(int capacity) =>
            new() { Id = Guid.NewGuid(), Title = "Test Course", MaxCapacity = capacity };

        [Fact]
        public async Task EnrollAsync_Throws_WhenCourseIsFull()
        {
            var student = NewStudent();
            var course = NewCourse(1);
            Arrange(student, course, new List<Enrollment>
            {
                new() { StudentId = Guid.NewGuid(), Status = EnrollmentStatus.Active }
            });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.EnrollAsync(student.Id, course.Id));
        }
        [Fact]
        public async Task GetAllAsync_ReturnsEnrollmentsWithNamesSortedByStudent()
        {
            var ada = new Student { Id = Guid.NewGuid(), FirstName = "Ada", LastName = "Obi" };
            var zed = new Student { Id = Guid.NewGuid(), FirstName = "Zed", LastName = "Okoro" };
            var course = new Course { Id = Guid.NewGuid(), Title = "Algorithms" };

            _students.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Student> { zed, ada });
            _courses.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course> { course });
            _enrollments.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Enrollment>
    {
        new() { StudentId = zed.Id, CourseId = course.Id, Status = EnrollmentStatus.Active },
        new() { StudentId = ada.Id, CourseId = course.Id, Status = EnrollmentStatus.Completed }
    });

            var result = (await _service.GetAllAsync()).ToList();

            Assert.Equal("Ada Obi", result[0].StudentName);
            Assert.Equal("Algorithms", result[0].CourseTitle);
            Assert.Equal("Zed Okoro", result[1].StudentName);
        }

        [Fact]
        public async Task EnrollAsync_Throws_WhenStudentAlreadyEnrolled()
        {
            var student = NewStudent();
            var course = NewCourse(5);
            Arrange(student, course, new List<Enrollment>
            {
                new() { StudentId = student.Id, Status = EnrollmentStatus.Active }
            });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.EnrollAsync(student.Id, course.Id));
        }

        [Fact]
        public async Task EnrollAsync_Succeeds_WhenSpaceAvailable()
        {
            var student = NewStudent();
            var course = NewCourse(2);
            Arrange(student, course, new List<Enrollment>
            {
                new() { StudentId = Guid.NewGuid(), Status = EnrollmentStatus.Active }
            });

            var result = await _service.EnrollAsync(student.Id, course.Id);

            Assert.Equal(EnrollmentStatus.Active, result.Status);
            _enrollments.Verify(r => r.AddAsync(It.IsAny<Enrollment>()), Times.Once);
            _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task EnrollAsync_IgnoresDroppedEnrollments_WhenCheckingCapacity()
        {
            var student = NewStudent();
            var course = NewCourse(1);
            Arrange(student, course, new List<Enrollment>
            {
                new() { StudentId = Guid.NewGuid(), Status = EnrollmentStatus.Dropped }
            });

            var result = await _service.EnrollAsync(student.Id, course.Id);

            Assert.Equal(EnrollmentStatus.Active, result.Status);
        }
        [Fact]
        public void Complete_SetsStatusToCompleted_WhenActive()
        {
            var enrollment = new Enrollment { Status = EnrollmentStatus.Active };

            enrollment.Complete();

            Assert.Equal(EnrollmentStatus.Completed, enrollment.Status);
        }

        [Fact]
        public void Complete_Throws_WhenNotActive()
        {
            var enrollment = new Enrollment { Status = EnrollmentStatus.Dropped };

            Assert.Throws<InvalidOperationException>(() => enrollment.Complete());
        }
    }
}