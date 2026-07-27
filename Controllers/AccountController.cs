using Microsoft.AspNetCore.Mvc;
using ApexLearn.Data;
using ApexLearn.Models;

namespace ApexLearn.Controllers
{
    public class AccountController : Controller
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _db.AuthenticateUser(email, password);
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", user.Role);

                if (user.Role == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.ErrorMessage = "Invalid Email or Password credentials.";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (string.IsNullOrWhiteSpace(model.FullName) || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.RegisterError = "All fields are required.";
                return View(model);
            }

            try
            {
                model.Role = "Student";
                if (_db.RegisterUser(model))
                {
                    TempData["SuccessMessage"] = "Registration successful! You can now log in.";
                    return RedirectToAction("Login");
                }
            }
            catch
            {
                ViewBag.RegisterError = "Registration failed. An account with this email already exists.";
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
