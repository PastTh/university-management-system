using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityManagementSystem.Domain.Entities
{
    public class Assignment
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }

        public Course Course { get; set; } = null!;
    }
}