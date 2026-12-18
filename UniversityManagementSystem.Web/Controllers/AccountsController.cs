using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;

namespace UniversityManagementSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AdminOnly")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountsController> _logger;

        public AccountsController(IAccountService accountService, ILogger<AccountsController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLoginRequestDto request)
        {
            try
            {
                // The response holds a password, so no browser or proxy should keep a copy.
                Response.Headers["Cache-Control"] = "no-store";

                var account = await _accountService.CreateLoginAsync(request);

                _logger.LogInformation("Admin {AdminId} created a {Role} login for person {PersonId}",
                    User.FindFirstValue(ClaimTypes.NameIdentifier), request.Role, request.PersonId);

                return Ok(account);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequestDto request)
        {
            try
            {
                Response.Headers["Cache-Control"] = "no-store";

                var account = await _accountService.ResetPasswordAsync(request);

                _logger.LogInformation("Admin {AdminId} reset the password for the {Role} login of person {PersonId}",
                    User.FindFirstValue(ClaimTypes.NameIdentifier), request.Role, request.PersonId);

                return Ok(account);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}