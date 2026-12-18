using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagementSystem.Application.Interfaces;

namespace UniversityManagementSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AdminOnly")]
    public class TranscriptsController : ControllerBase
    {
        private readonly ITranscriptService _transcriptService;

        public TranscriptsController(ITranscriptService transcriptService)
        {
            _transcriptService = transcriptService;
        }

        [HttpGet("{studentId:guid}")]
        public async Task<IActionResult> Get(Guid studentId)
        {
            try
            {
                return Ok(await _transcriptService.GetTranscriptAsync(studentId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}