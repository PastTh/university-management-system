using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Infrastructure.Identity;

namespace UniversityManagementSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _tokenService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            IJwtTokenService tokenService,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                _logger.LogWarning("Login attempt for an account that does not exist");
                return Unauthorized("Invalid email or password.");
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                _logger.LogWarning("Login blocked: user {UserId} is locked out", user.Id);
                return StatusCode(StatusCodes.Status429TooManyRequests,
                    "Too many failed attempts. Please wait a few minutes and try again.");
            }

            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                await _userManager.AccessFailedAsync(user);
                _logger.LogWarning("Failed login for user {UserId}", user.Id);
                return Unauthorized("Invalid email or password.");
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.GenerateToken(
                user.Id, user.Email!, roles,
                user.DepartmentId, user.StudentId, user.LecturerId,
                user.MustChangePassword);

            _logger.LogInformation("User {UserId} signed in", user.Id);

            return Ok(new { token });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = userId == null ? null : await _userManager.FindByIdAsync(userId);
            if (user == null) return Unauthorized();

            if (dto.NewPassword == dto.CurrentPassword)
                return BadRequest("Please choose a password that is different from the current one.");

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
            {
                _logger.LogInformation("Password change rejected for user {UserId}", user.Id);
                return BadRequest(string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            if (user.MustChangePassword)
            {
                user.MustChangePassword = false;
                await _userManager.UpdateAsync(user);
            }

            _logger.LogInformation("User {UserId} changed their password", user.Id);

            // The old token still says "must change password", so hand back a fresh one.
            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.GenerateToken(
                user.Id, user.Email!, roles,
                user.DepartmentId, user.StudentId, user.LecturerId,
                mustChangePassword: false);

            return Ok(new { token });
        }
    }
}