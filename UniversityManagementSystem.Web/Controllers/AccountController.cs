using Microsoft.AspNetCore.Mvc;

namespace UniversityManagementSystem.Web.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login() => View();
    }
}