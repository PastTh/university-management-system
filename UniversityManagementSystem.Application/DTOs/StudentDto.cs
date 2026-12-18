using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityManagementSystem.Application.DTOs
{
    public class StudentDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MatricNumber { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
    }
}