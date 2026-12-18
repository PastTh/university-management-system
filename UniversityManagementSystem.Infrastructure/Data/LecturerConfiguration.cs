using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagementSystem.Domain.Entities;

namespace UniversityManagementSystem.Infrastructure.Data.Configurations
{
    public class LecturerConfiguration : IEntityTypeConfiguration<Lecturer>
    {
        public void Configure(EntityTypeBuilder<Lecturer> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(l => l.Email).IsUnique();

            builder.HasMany(l => l.Courses)
                .WithOne()
                .HasForeignKey(c => c.LecturerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}