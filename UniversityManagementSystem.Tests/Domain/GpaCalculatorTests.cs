using UniversityManagementSystem.Domain.Enums;
using UniversityManagementSystem.Domain.Services;
using Xunit;

namespace UniversityManagementSystem.Tests.Domain
{
    public class GpaCalculatorTests
    {
        [Fact]
        public void Calculate_ReturnsZero_WhenNoCourses()
        {
            var result = GpaCalculator.Calculate(new List<GradedCourse>());

            Assert.Equal(0.0, result);
        }

        [Fact]
        public void Calculate_WeightsGradesByCreditUnits()
        {
            var courses = new List<GradedCourse>
            {
                new(GradeType.A, 3),
                new(GradeType.C, 1)
            };

            // (5*3 + 3*1) / 4 = 4.5
            Assert.Equal(4.5, GpaCalculator.Calculate(courses));
        }

        [Fact]
        public void Calculate_CountsFailedCourses()
        {
            var courses = new List<GradedCourse>
            {
                new(GradeType.A, 3),
                new(GradeType.F, 3)
            };

            // (15 + 0) / 6 = 2.5
            Assert.Equal(2.5, GpaCalculator.Calculate(courses));
        }
    }
}