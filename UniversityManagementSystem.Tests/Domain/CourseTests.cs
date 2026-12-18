using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.Enums;
using Xunit;

namespace UniversityManagementSystem.Tests.Domain
{
    public class CourseTests
    {
        [Fact]
        public void HasAvailableSlot_ReturnsTrue_WhenBelowCapacity()
        {
            var course = new Course { MaxCapacity = 2 };
            course.Enrollments.Add(new Enrollment { Status = EnrollmentStatus.Active });

            var result = course.HasAvailableSlot();

            Assert.True(result);
        }

        [Fact]
        public void HasAvailableSlot_ReturnsFalse_WhenAtCapacity()
        {
            var course = new Course { MaxCapacity = 2 };
            course.Enrollments.Add(new Enrollment { Status = EnrollmentStatus.Active });
            course.Enrollments.Add(new Enrollment { Status = EnrollmentStatus.Active });

            var result = course.HasAvailableSlot();

            Assert.False(result);
        }

        [Fact]
        public void HasAvailableSlot_IgnoresDroppedEnrollments()
        {
            var course = new Course { MaxCapacity = 1 };
            course.Enrollments.Add(new Enrollment { Status = EnrollmentStatus.Dropped });

            var result = course.HasAvailableSlot();

            Assert.True(result);
        }
    }
}