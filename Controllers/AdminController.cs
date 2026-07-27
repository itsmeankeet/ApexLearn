using Microsoft.AspNetCore.Mvc;
using ApexLearn.Data;
using ApexLearn.Models;

namespace ApexLearn.Controllers
{
    public class AdminController : Controller
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Courses = _db.GetAllCourses();
            ViewBag.Users = _db.GetAllUsers();
            ViewBag.Categories = _db.GetCategories();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            return View();
        }

        [HttpPost]
        public IActionResult CreateCourse(Course course)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("Login", "Account");

            if (_db.AddCourse(course))
            {
                TempData["SuccessMessage"] = $"New Course under category '{course.Category}' added successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to add new course.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult EditCourse(Course course)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("Login", "Account");

            if (_db.UpdateCourse(course))
            {
                TempData["SuccessMessage"] = "Course content, teaching assets, and quiz updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update course details.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteCourse(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("Login", "Account");

            if (_db.DeleteCourse(id))
            {
                TempData["SuccessMessage"] = "Course and associated assets deleted successfully!";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("Login", "Account");

            if (_db.DeleteUser(id))
            {
                TempData["SuccessMessage"] = "User account removed!";
            }
            return RedirectToAction("Index");
        }
    }
}
