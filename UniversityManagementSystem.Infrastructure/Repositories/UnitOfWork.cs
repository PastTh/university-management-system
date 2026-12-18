using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Infrastructure.Data;

namespace UniversityManagementSystem.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UniversityDbContext _context;

        public IRepository<Student> Students { get; }
        public IRepository<Course> Courses { get; }
        public IRepository<Enrollment> Enrollments { get; }
        public IRepository<Lecturer> Lecturers { get; }
        public IRepository<Assignment> Assignments { get; }
        public IRepository<Department> Departments { get; }

        public UnitOfWork(UniversityDbContext context)
        {
            _context = context;
            Students = new Repository<Student>(_context);
            Courses = new Repository<Course>(_context);
            Enrollments = new Repository<Enrollment>(_context);
            Lecturers = new Repository<Lecturer>(_context);
            Assignments = new Repository<Assignment>(_context);
            Departments = new Repository<Department>(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}