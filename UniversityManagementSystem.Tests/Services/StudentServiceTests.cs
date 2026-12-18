using System.Linq.Expressions;
using Moq;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Application.Services;
using UniversityManagementSystem.Domain.Entities;
using Xunit;

namespace UniversityManagementSystem.Tests.Services
{
    public class StudentServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IRepository<Student>> _students = new();
        private readonly Mock<IRepository<Department>> _departments = new();
        private readonly Mock<IRepository<Enrollment>> _enrollments = new();
        private readonly StudentService _service;

        public StudentServiceTests()
        {
            _uow.Setup(u => u.Students).Returns(_students.Object);
            _uow.Setup(u => u.Departments).Returns(_departments.Object);
            _uow.Setup(u => u.Enrollments).Returns(_enrollments.Object);
            _service = new StudentService(_uow.Object);
        }

        private static CreateStudentDto NewDto(Guid departmentId) => new()
        {
            FirstName = "Ada",
            LastName = "Obi",
            Email = "ada@example.com",
            DepartmentId = departmentId
        };

        private void DepartmentExists(Guid id) =>
            _departments.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(new Department { Id = id, Name = "Computer Science" });

        private void NoEmailMatches() =>
            _students.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Student, bool>>>()))
                .ReturnsAsync(new List<Student>());

        [Fact]
        public async Task CreateAsync_Throws_WhenDepartmentDoesNotExist()
        {
            _departments.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Department?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _service.CreateAsync(NewDto(Guid.NewGuid())));
        }

        [Fact]
        public async Task CreateAsync_Throws_WhenEmailAlreadyExists()
        {
            var departmentId = Guid.NewGuid();
            DepartmentExists(departmentId);
            _students.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Student, bool>>>()))
                .ReturnsAsync(new List<Student> { new() { Id = Guid.NewGuid(), Email = "ada@example.com" } });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(NewDto(departmentId)));
        }

        [Fact]
        public async Task CreateAsync_SkipsMatricNumbersThatAreAlreadyTaken()
        {
            var departmentId = Guid.NewGuid();
            var year = DateTime.UtcNow.Year;
            DepartmentExists(departmentId);
            NoEmailMatches();
            _students.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Student>
            {
                new() { MatricNumber = $"UMS/{year}/001" },
                new() { MatricNumber = $"UMS/{year}/003" }
            });

            var result = await _service.CreateAsync(NewDto(departmentId));

            Assert.Equal($"UMS/{year}/004", result.MatricNumber);
        }

        [Fact]
        public async Task DeleteAsync_Throws_WhenStudentHasEnrollments()
        {
            var studentId = Guid.NewGuid();
            _students.Setup(r => r.GetByIdAsync(studentId)).ReturnsAsync(new Student { Id = studentId });
            _enrollments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Enrollment, bool>>>()))
                .ReturnsAsync(new List<Enrollment> { new() { StudentId = studentId } });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.DeleteAsync(studentId));
        }
        [Fact]
        public async Task GetByIdAsync_Throws_WhenStudentIsInAnotherDepartment()
        {
            var student = new Student { Id = Guid.NewGuid(), DepartmentId = Guid.NewGuid() };
            _students.Setup(r => r.GetByIdAsync(student.Id)).ReturnsAsync(student);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _service.GetByIdAsync(student.Id, Guid.NewGuid()));
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsStudent_WhenInOwnDepartment()
        {
            var departmentId = Guid.NewGuid();
            var student = new Student { Id = Guid.NewGuid(), FirstName = "Ada", DepartmentId = departmentId };
            _students.Setup(r => r.GetByIdAsync(student.Id)).ReturnsAsync(student);

            var result = await _service.GetByIdAsync(student.Id, departmentId);

            Assert.NotNull(result);
            Assert.Equal("Ada", result!.FirstName);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsAnyStudent_WhenNoScope()
        {
            var student = new Student { Id = Guid.NewGuid(), FirstName = "Ada", DepartmentId = Guid.NewGuid() };
            _students.Setup(r => r.GetByIdAsync(student.Id)).ReturnsAsync(student);

            var result = await _service.GetByIdAsync(student.Id, null);

            Assert.NotNull(result);
        }
    }
}