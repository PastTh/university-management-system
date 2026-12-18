using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Application.Interfaces;

namespace UniversityManagementSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AllUsers")]
    public class MeController : ControllerBase
    {
        private readonly ITranscriptService _transcriptService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;

        public MeController(
            ITranscriptService transcriptService,
            IEnrollmentService enrollmentService,
            ICourseService courseService)
        {
            _transcriptService = transcriptService;
            _enrollmentService = enrollmentService;
            _courseService = courseService;
        }

        [HttpGet("transcript")]
        public async Task<IActionResult> MyTranscript()
        {
            if (!Guid.TryParse(User.FindFirst("studentId")?.Value, out var studentId))
                return Forbid();

            try
            {
                return Ok(await _transcriptService.GetTranscriptAsync(studentId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("enrollments")]
        public async Task<IActionResult> MyEnrollments()
        {
            if (!Guid.TryParse(User.FindFirst("studentId")?.Value, out var studentId))
                return Forbid();

            try
            {
                return Ok(await _enrollmentService.GetByStudentAsync(studentId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("courses")]
        public async Task<IActionResult> MyCourses()
        {
            if (!Guid.TryParse(User.FindFirst("lecturerId")?.Value, out var lecturerId))
                return Forbid();

            return Ok(await _courseService.GetByLecturerAsync(lecturerId));
        }
    }
}