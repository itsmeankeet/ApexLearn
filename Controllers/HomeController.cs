using Microsoft.AspNetCore.Mvc;
using ApexLearn.Data;

namespace ApexLearn.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public IActionResult Index()
        {
            var featuredCourses = _db.GetAllCourses().Take(3).ToList();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            return View(featuredCourses);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
