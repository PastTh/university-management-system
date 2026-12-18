using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Application.DTOs;
using UniversityManagementSystem.Application.Interfaces;
using UniversityManagementSystem.Domain.Constants;
using UniversityManagementSystem.Web.Extensions;

namespace UniversityManagementSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AllUsers")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (User.IsInRole(Roles.Admin))
                return Ok(await _courseService.GetAllAsync());

            var claim = User.FindFirst("departmentId")?.Value;
            if (!Guid.TryParse(claim, out var departmentId))
                return Forbid();

            return Ok(await _courseService.GetByDepartmentAsync(departmentId));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var course = await _courseService.GetByIdAsync(id, User.GetDepartmentScope());
                return course == null ? NotFound() : Ok(course);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet("{id:guid}/roster")]
        [Authorize(Policy = "LecturerOrAdmin")]
        public async Task<IActionResult> GetRoster(Guid id)
        {
            try
            {
                return Ok(await _courseService.GetRosterAsync(id, User.GetDepartmentScope()));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(CreateCourseDto dto)
        {
            try
            {
                var created = await _courseService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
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

        [HttpPut("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(Guid id, CreateCourseDto dto)
        {
            try
            {
                await _courseService.UpdateAsync(id, dto);
                return NoContent();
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