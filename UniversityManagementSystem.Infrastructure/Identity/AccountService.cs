using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Application.Common;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Constants;

namespace UniversityManagementSystem.Infrastructure.Identity
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public AccountService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<AccountCreatedDto> CreateLoginAsync(CreateLoginRequestDto request)
        {
            string email;
            Guid departmentId;
            Guid? studentId = null;
            Guid? lecturerId = null;

            if (request.Role == Roles.Student)
            {
                var student = await _unitOfWork.Students.GetByIdAsync(request.PersonId)
                    ?? throw new KeyNotFoundException("Student not found.");

                email = student.Email;
                departmentId = student.DepartmentId;
                studentId = student.Id;
            }
            else if (request.Role == Roles.Lecturer)
            {
                var lecturer = await _unitOfWork.Lecturers.GetByIdAsync(request.PersonId)
                    ?? throw new KeyNotFoundException("Lecturer not found.");

                email = lecturer.Email;
                departmentId = lecturer.DepartmentId;
                lecturerId = lecturer.Id;
            }
            else
            {
                throw new InvalidOperationException("A login can only be created for a Student or a Lecturer.");
            }

            // One login per person, and one login per email.
            var alreadyLinked = studentId.HasValue
                ? await _userManager.Users.AnyAsync(u => u.StudentId == studentId)
                : await _userManager.Users.AnyAsync(u => u.LecturerId == lecturerId);

            if (alreadyLinked || await _userManager.FindByEmailAsync(email) != null)
                throw new InvalidOperationException("This person already has a login.");

            var password = TemporaryPassword.Generate();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DepartmentId = departmentId,
                StudentId = studentId,
                LecturerId = lecturerId,
                MustChangePassword = true
            };

            var created = await _userManager.CreateAsync(user, password);
            if (!created.Succeeded)
                throw new InvalidOperationException(string.Join(" ", created.Errors.Select(e => e.Description)));

            var roleResult = await _userManager.AddToRoleAsync(user, request.Role);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);   // don't leave a login with no role behind
                throw new InvalidOperationException("Could not assign the role, so no login was created.");
            }

            return new AccountCreatedDto
            {
                Email = email,
                Role = request.Role,
                TemporaryPassword = password
            };
        }

        public async Task<AccountCreatedDto> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            ApplicationUser? user;

            if (request.Role == Roles.Student)
                user = await _userManager.Users.FirstOrDefaultAsync(u => u.StudentId == request.PersonId);
            else if (request.Role == Roles.Lecturer)
                user = await _userManager.Users.FirstOrDefaultAsync(u => u.LecturerId == request.PersonId);
            else
                throw new InvalidOperationException("A password can only be reset for a Student or a Lecturer.");

            if (user == null)
                throw new KeyNotFoundException("This person does not have a login yet. Use Create login first.");

            var password = TemporaryPassword.Generate();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var reset = await _userManager.ResetPasswordAsync(user, token, password);
             
            if (!reset.Succeeded)
                throw new InvalidOperationException(string.Join(" ", reset.Errors.Select(e => e.Description)));

            // The new password is temporary, so the person must choose their own on next sign-in.
            user.MustChangePassword = true;
            await _userManager.UpdateAsync(user);

            // A reset also unlocks an account that was locked out by failed attempts.
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);

            return new AccountCreatedDto
            {
                Email = user.Email!,
                Role = request.Role,
                TemporaryPassword = password
            };
        }
    }
}