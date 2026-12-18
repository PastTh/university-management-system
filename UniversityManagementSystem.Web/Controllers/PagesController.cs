using Microsoft.AspNetCore.Mvc;

namespace UniversityManagementSystem.Web.Controllers
{
    public class PagesController : Controller
    {
        [HttpGet("students")]
        public IActionResult Students() => View();

        [HttpGet("courses")]
        public IActionResult Courses() => View();
        [HttpGet("enrollments")]
        public IActionResult Enrollments() => View();
        [HttpGet("courses/{id:guid}/roster")]
        public IActionResult Roster(Guid id) => View(id);
        [HttpGet("my-transcript")]
        public IActionResult MyTranscript() => View();
        [HttpGet("change-password")]
        public IActionResult ChangePassword() => View();
        [HttpGet("lecturers")]
        public IActionResult Lecturers() => View();
        [HttpGet("departments")]
        public IActionResult Departments() => View();
    }
}