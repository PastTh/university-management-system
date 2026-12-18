using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityManagementSystem.Domain.Entities
{
    public class Lecturer
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}