using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using UniversityManagementSystem.Domain.Constants;
using UniversityManagementSystem.Domain.Entities;
using UniversityManagementSystem.Domain.Enums;
using UniversityManagementSystem.Domain.ValueObjects;
using UniversityManagementSystem.Infrastructure.Identity;

namespace UniversityManagementSystem.Infrastructure.Data
{
    public static class DbSeeder
    {
        private static readonly Guid DepartmentId =
            Guid.Parse("11111111-1111-1111-1111-111111111111");

        private static readonly Guid HistoryDepartmentId =
            Guid.Parse("22222222-2222-2222-2222-222222222222");

        public static async Task SeedAsync(
            UniversityDbContext context,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            bool seedDemoData)
        {
            await SeedRolesAsync(roleManager);
            await SeedFirstAdminAsync(userManager, configuration, seedDemoData);

            if (seedDemoData)
                await SeedDemoDataAsync(context, userManager);
        }

        // ---------- Always runs ----------

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { Roles.Admin, Roles.Lecturer, Roles.Student };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // A real deployment needs one Admin to exist. It comes from settings, never from code.
        private static async Task SeedFirstAdminAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            bool demoMode)
        {
            if ((await userManager.GetUsersInRoleAsync(Roles.Admin)).Any()) return;

            var email = configuration["Seed:AdminEmail"];
            var password = configuration["Seed:AdminPassword"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                // Demo mode creates its own admin below.
                if (demoMode) return;

                throw new InvalidOperationException(
                    "No Admin account exists. Set Seed:AdminEmail and Seed:AdminPassword " +
                    "(User Secrets or environment variables) for the first start.");
            }

            await EnsureUserAsync(userManager, email, password, Roles.Admin, null);
        }

        // ---------- Demo mode only ----------

        private static async Task SeedDemoDataAsync(
            UniversityDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            if (!context.Departments.Any())
            {
                context.Departments.AddRange(
                    new Department { Id = DepartmentId, Name = "Computer Science" },
                    new Department { Id = HistoryDepartmentId, Name = "History" });
                await context.SaveChangesAsync();
            }

            await EnsureUserAsync(userManager, "admin@ums.com", "Admin@12345", Roles.Admin, null);
            await EnsureUserAsync(userManager, "lecturer@ums.com", "Lecturer@12345", Roles.Lecturer, DepartmentId);
            await EnsureUserAsync(userManager, "student@ums.com", "Student@12345", Roles.Student, DepartmentId);

            Student student;
            Lecturer lecturer;
            Course course;

            if (!context.Students.Any())
            {
                student = new Student
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Test",
                    LastName = "Student",
                    Email = "test.student@example.com",
                    MatricNumber = "UMS/2026/001",
                    DepartmentId = DepartmentId,
                    EnrollmentDate = DateTime.UtcNow
                };
                context.Students.Add(student);
                await context.SaveChangesAsync();
            }
            else
            {
                student = context.Students.First();
            }

            if (!context.Lecturers.Any())
            {
                lecturer = new Lecturer
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Test",
                    LastName = "Lecturer",
                    Email = "test.lecturer@example.com",
                    DepartmentId = DepartmentId
                };
                context.Lecturers.Add(lecturer);
                await context.SaveChangesAsync();
            }
            else
            {
                lecturer = context.Lecturers.First();
            }

            if (!context.Courses.Any())
            {
                course = new Course
                {
                    Id = Guid.NewGuid(),
                    Code = "Test",
                    Title = "Test Course",
                    CreditUnits = 3,
                    MaxCapacity = 30,
                    LecturerId = lecturer.Id,
                    DepartmentId = lecturer.DepartmentId
                };
                context.Courses.Add(course);
                await context.SaveChangesAsync();
            }
            else
            {
                course = context.Courses.First();
            }

            if (!context.Enrollments.Any())
            {
                var enrollment = new Enrollment
                {
                    Id = Guid.NewGuid(),
                    StudentId = student.Id,
                    CourseId = course.Id,
                    Student = student,
                    Course = course,
                    EnrolledOn = DateTime.UtcNow,
                    Status = EnrollmentStatus.Active,
                    Semester = Semester.First,
                    Session = new AcademicSession(2026)
                };
                context.Enrollments.Add(enrollment);
                await context.SaveChangesAsync();
            }

            if (!context.Assignments.Any())
            {
                var assignment = new Assignment
                {
                    Id = Guid.NewGuid(),
                    CourseId = course.Id,
                    Course = course,
                    Title = "Test Assignment",
                    DueDate = DateTime.UtcNow.AddDays(14)
                };
                context.Assignments.Add(assignment);
                await context.SaveChangesAsync();
            }

            // Link the demo logins to their records.
            var linkedStudent = context.Students.First(s => s.Email == "test.student@example.com");
            var linkedLecturer = context.Lecturers.First(l => l.Email == "test.lecturer@example.com");

            await LinkUserAsync(userManager, "student@ums.com", linkedStudent.Id, null);
            await LinkUserAsync(userManager, "lecturer@ums.com", null, linkedLecturer.Id);
        }

        // ---------- Helpers ----------

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email, string password, string role, Guid? departmentId)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    DepartmentId = departmentId
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        $"Could not create {email}: " + string.Join(" ", result.Errors.Select(e => e.Description)));

                await userManager.AddToRoleAsync(user, role);
            }
            else if (user.DepartmentId != departmentId)
            {
                user.DepartmentId = departmentId;
                await userManager.UpdateAsync(user);
            }
        }

        private static async Task LinkUserAsync(
            UserManager<ApplicationUser> userManager,
            string email, Guid? studentId, Guid? lecturerId)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null) return;

            if (user.StudentId == studentId && user.LecturerId == lecturerId) return;

            user.StudentId = studentId;
            user.LecturerId = lecturerId;
            await userManager.UpdateAsync(user);
        }
    }
}