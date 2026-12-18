using System;
using System.Collections.Generic;
using System.Text;

using UniversityManagementSystem.Domain.Enums;

namespace UniversityManagementSystem.Application.DTOs
{
    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public EnrollmentStatus Status { get; set; }
        public GradeType? Grade { get; set; }
    }
}