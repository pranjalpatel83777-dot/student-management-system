using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class KioskController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
