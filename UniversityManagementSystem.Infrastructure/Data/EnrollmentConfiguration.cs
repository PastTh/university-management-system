using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.ValueObjects;

namespace UniversityManagementSystem.Infrastructure.Data.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.EnrolledOn)
                .IsRequired();

            builder.Property(e => e.Status)
                .IsRequired();

            builder.Property(e => e.Semester)
                .IsRequired();

            // AcademicSession is a value object (record), not a normal property.
            // Store it as a string like "2025/2026" and parse it back on read.
            builder.Property(e => e.Session)
                .HasConversion(
                    session => session.ToString(),
                    value => new AcademicSession(int.Parse(value.Split('/')[0])))
                .IsRequired()
                .HasMaxLength(20);

            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent the same student enrolling in the same course twice in the same session
            builder.HasIndex(e => new { e.StudentId, e.CourseId, e.Semester })
                .IsUnique();
        }
    }
}