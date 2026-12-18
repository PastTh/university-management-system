using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Enums;
using UniversityManagementSystem.Domain.Services;

namespace UniversityManagementSystem.Application.Services
{
    public class TranscriptService : ITranscriptService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TranscriptService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TranscriptDto> GetTranscriptAsync(Guid studentId)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student not found.");

            // Only finished and graded courses count towards a transcript
            var enrollments = await _unitOfWork.Enrollments.FindAsync(e =>
                e.StudentId == studentId &&
                e.Status == EnrollmentStatus.Completed &&
                e.Grade != null);

            var courses = (await _unitOfWork.Courses.GetAllAsync()).ToDictionary(c => c.Id);

            var lines = enrollments
                .Where(e => courses.ContainsKey(e.CourseId))
                .Select(e => new TranscriptLineDto
                {
                    CourseCode = courses[e.CourseId].Code,
                    CourseTitle = courses[e.CourseId].Title,
                    CreditUnits = courses[e.CourseId].CreditUnits,
                    Grade = e.Grade!.Value
                })
                .ToList();

            var gpa = GpaCalculator.Calculate(
                lines.Select(l => new GradedCourse(l.Grade, l.CreditUnits)));

            return new TranscriptDto
            {
                StudentName = $"{student.FirstName} {student.LastName}",
                MatricNumber = student.MatricNumber,
                Gpa = gpa,
                TotalCreditUnits = lines.Sum(l => l.CreditUnits),
                Courses = lines
            };
        }
    }
}