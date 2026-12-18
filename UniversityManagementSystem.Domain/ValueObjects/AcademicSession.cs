using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityManagementSystem.Domain.ValueObjects
{
    public record AcademicSession
    {
        public int StartYear { get; }
        public int EndYear => StartYear + 1;

        public AcademicSession(int startYear)
        {
            if (startYear < 2000)
                throw new ArgumentException("Invalid start year.", nameof(startYear));

            StartYear = startYear;
        }

        public override string ToString() => $"{StartYear}/{EndYear}";
    }
}