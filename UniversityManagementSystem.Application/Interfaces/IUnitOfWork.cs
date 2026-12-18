using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.Domain.Entities;

namespace UniversityManagementSystem.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Student> Students { get; }
        IRepository<Course> Courses { get; }
        IRepository<Enrollment> Enrollments { get; }
        IRepository<Lecturer> Lecturers { get; }
        IRepository<Assignment> Assignments { get; }
        IRepository<Department> Departments { get; }

        Task<int> SaveChangesAsync();
        
    }
}
