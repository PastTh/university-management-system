using System;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.Enums;
using Xunit;

namespace UniversityManagementSystem.Tests.Domain
{
    public class EnrollmentTests
    {
        [Fact]
        public void SetGrade_Throws_WhenStatusIsNotCompleted()
        {
            var enrollment = new Enrollment { Status = EnrollmentStatus.Active };

            Assert.Throws<InvalidOperationException>(() => enrollment.SetGrade(GradeType.A));
        }

        [Fact]
        public void SetGrade_Succeeds_WhenStatusIsCompleted()
        {
            var enrollment = new Enrollment { Status = EnrollmentStatus.Completed };

            enrollment.SetGrade(GradeType.A);

            Assert.Equal(GradeType.A, enrollment.Grade);
        }
    }
}