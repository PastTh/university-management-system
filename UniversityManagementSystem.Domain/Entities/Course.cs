using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.Domain.Enums;

namespace UniversityManagementSystem.Domain.Entities
{
    public class Course
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int CreditUnits { get; set; }
        public int MaxCapacity { get; set; }
        public Guid LecturerId { get; set; }
        public Guid DepartmentId { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

        public bool HasAvailableSlot()
        {
            var activeCount = Enrollments.Count(e => e.Status == EnrollmentStatus.Active);
            return activeCount < MaxCapacity;
        }
    }
}