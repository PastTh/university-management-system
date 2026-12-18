using System;
using System.Collections.Generic;
using System.Text;
using UniversityManagementSystem.Domain.Enums;
using UniversityManagementSystem.Domain.ValueObjects;

using UniversityManagementSystem.Domain.Enums;
using UniversityManagementSystem.Domain.ValueObjects;

namespace UniversityManagementSystem.Domain.Entities
{
    public class Enrollment
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public DateTime EnrolledOn { get; set; }

        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
        public Semester Semester { get; set; }
        public AcademicSession Session { get; set; } = null!;
        public GradeType? Grade { get; private set; }

        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;

        public void SetGrade(GradeType grade)
        {
            if (Status != EnrollmentStatus.Completed)
                throw new InvalidOperationException("Grade can only be set once the enrollment is marked Completed.");

            Grade = grade;
        }
        public void Complete()
        {
            if (Status != EnrollmentStatus.Active)
                throw new InvalidOperationException("Only an active enrollment can be completed.");

            Status = EnrollmentStatus.Completed;
        }
    }
}