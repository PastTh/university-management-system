using UniversityManagementSystem.Domain.Enums;

namespace UniversityManagementSystem.Domain.Services
{
    public record GradedCourse(GradeType Grade, int CreditUnits);

    public static class GpaCalculator
    {
        public static double Calculate(IEnumerable<GradedCourse> courses)
        {
            var list = courses.ToList();

            var totalUnits = list.Sum(c => c.CreditUnits);
            if (totalUnits == 0) return 0;

            // GradeType values are the grade points (A = 5 ... F = 0)
            var totalPoints = list.Sum(c => (int)c.Grade * c.CreditUnits);

            return Math.Round((double)totalPoints / totalUnits, 2);
        }
    }
}