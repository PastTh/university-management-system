using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Constants;

namespace UniversityManagementSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Enroll(EnrollRequestDto dto)
        {
            try
            {
                return Ok(await _enrollmentService.EnrollAsync(dto.StudentId, dto.CourseId));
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

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _enrollmentService.GetAllAsync());
        }

        [HttpGet("student/{studentId:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetByStudent(Guid studentId)
        {
            try
            {
                return Ok(await _enrollmentService.GetByStudentAsync(studentId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id:guid}/complete")]
        [Authorize(Policy = "LecturerOrAdmin")]
        public async Task<IActionResult> Complete(Guid id)
        {
            try
            {
                await _enrollmentService.CompleteAsync(id, GetDepartmentScope());
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut("{id:guid}/grade")]
        [Authorize(Policy = "LecturerOrAdmin")]
        public async Task<IActionResult> RecordGrade(Guid id, RecordGradeDto dto)
        {
            try
            {
                await _enrollmentService.RecordGradeAsync(id, dto.Grade, GetDepartmentScope());
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // Admin = no restriction (null). Anyone else is limited to the
        // department written on their token. No department = nothing matches.
        private Guid? GetDepartmentScope()
        {
            if (User.IsInRole(Roles.Admin)) return null;

            var claim = User.FindFirst("departmentId")?.Value;
            return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
        }
    }
}