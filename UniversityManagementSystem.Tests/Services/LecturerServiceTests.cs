using System.Linq.Expressions;
using Moq;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Application.Services;
using UniversityManagementSystem.Domain.Entities;
using Xunit;

namespace UniversityManagementSystem.Tests.Services
{
    public class LecturerServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IRepository<Lecturer>> _lecturers = new();
        private readonly Mock<IRepository<Department>> _departments = new();
        private readonly LecturerService _service;

        public LecturerServiceTests()
        {
            _uow.Setup(u => u.Lecturers).Returns(_lecturers.Object);
            _uow.Setup(u => u.Departments).Returns(_departments.Object);
            _service = new LecturerService(_uow.Object);
        }

        private static CreateLecturerDto NewDto(Guid departmentId) => new()
        {
            FirstName = "Ngozi",
            LastName = "Adeyemi",
            Email = "ngozi.adeyemi@example.com",
            DepartmentId = departmentId
        };

        private void DepartmentExists(Guid id) =>
            _departments.Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(new Department { Id = id, Name = "History" });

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
            _lecturers.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Lecturer, bool>>>()))
                .ReturnsAsync(new List<Lecturer> { new() { Email = "ngozi.adeyemi@example.com" } });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(NewDto(departmentId)));
        }

        [Fact]
        public async Task CreateAsync_AddsTheLecturerAndReturnsIt()
        {
            var departmentId = Guid.NewGuid();
            DepartmentExists(departmentId);
            _lecturers.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Lecturer, bool>>>()))
                .ReturnsAsync(new List<Lecturer>());

            var result = await _service.CreateAsync(NewDto(departmentId));

            Assert.Equal("Ngozi Adeyemi", result.FullName);
            Assert.Equal(departmentId, result.DepartmentId);
            _lecturers.Verify(r => r.AddAsync(It.IsAny<Lecturer>()), Times.Once);
            _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}