using System.Linq.Expressions;
using Moq;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Application.Services;
using UniversityManagementSystem.Domain.Entities;
using Xunit;

namespace UniversityManagementSystem.Tests.Services
{
    public class DepartmentServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IRepository<Department>> _departments = new();
        private readonly DepartmentService _service;

        public DepartmentServiceTests()
        {
            _uow.Setup(u => u.Departments).Returns(_departments.Object);
            _service = new DepartmentService(_uow.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsDepartmentsSortedByName()
        {
            _departments.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Department>
            {
                new() { Id = Guid.NewGuid(), Name = "History" },
                new() { Id = Guid.NewGuid(), Name = "Computer Science" }
            });

            var result = (await _service.GetAllAsync()).ToList();

            Assert.Equal("Computer Science", result[0].Name);
            Assert.Equal("History", result[1].Name);
        }

        [Fact]
        public async Task CreateAsync_Throws_WhenNameAlreadyExists()
        {
            _departments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Department, bool>>>()))
                .ReturnsAsync(new List<Department> { new() { Id = Guid.NewGuid(), Name = "History" } });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(new CreateDepartmentDto { Name = "History" }));
        }

        [Fact]
        public async Task CreateAsync_TrimsTheNameAndAddsTheDepartment()
        {
            _departments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Department, bool>>>()))
                .ReturnsAsync(new List<Department>());

            var result = await _service.CreateAsync(new CreateDepartmentDto { Name = "  Law  " });

            Assert.Equal("Law", result.Name);
            _departments.Verify(r => r.AddAsync(It.IsAny<Department>()), Times.Once);
            _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task RenameAsync_Throws_WhenDepartmentDoesNotExist()
        {
            _departments.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Department?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _service.RenameAsync(Guid.NewGuid(), new CreateDepartmentDto { Name = "Law" }));
        }

        [Fact]
        public async Task RenameAsync_AllowsAChangeToTheDepartmentsOwnName()
        {
            var department = new Department { Id = Guid.NewGuid(), Name = "history" };
            _departments.Setup(r => r.GetByIdAsync(department.Id)).ReturnsAsync(department);
            _departments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Department, bool>>>()))
                .ReturnsAsync(new List<Department> { department });

            await _service.RenameAsync(department.Id, new CreateDepartmentDto { Name = "History" });

            Assert.Equal("History", department.Name);
            _departments.Verify(r => r.Update(department), Times.Once);
        }
    }
}