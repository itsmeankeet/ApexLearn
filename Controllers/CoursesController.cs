using Microsoft.AspNetCore.Mvc;
using ApexLearn.Data;

namespace ApexLearn.Controllers
{
    public class CoursesController : Controller
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public IActionResult Index(string? category, string? search)
        {
            var courses = _db.GetAllCourses(category, search);
            ViewBag.SelectedCategory = category ?? "All";
            ViewBag.SearchQuery = search ?? "";
            ViewBag.Categories = _db.GetCategories();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            var userId = HttpContext.Session.GetInt32("UserId");
            var enrolledCourseIds = new List<int>();
            if (userId != null)
            {
                enrolledCourseIds = _db.GetUserEnrollments(userId.Value).Select(e => e.CourseId).ToList();
            }
            ViewBag.EnrolledCourseIds = enrolledCourseIds;

            return View(courses);
        }

        public IActionResult Details(int id)
        {
            var course = _db.GetCourseById(id);
            if (course == null) return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId");
            ViewBag.UserId = userId;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.Discussions = _db.GetCourseDiscussions(id);

            bool isEnrolled = false;
            bool isQuizPassed = false;
            if (userId != null)
            {
                var enrollments = _db.GetUserEnrollments(userId.Value);
                isEnrolled = enrollments.Any(e => e.CourseId == id);
                int highestScore = _db.GetHighestQuizScore(userId.Value, id);
                isQuizPassed = highestScore >= 4;
            }
            ViewBag.IsEnrolled = isEnrolled;
            ViewBag.IsQuizPassed = isQuizPassed;

            return View(course);
        }

        public IActionResult Lab(int id)
        {
            var course = _db.GetCourseById(id);
            if (course == null) return NotFound();

            ViewBag.UserId = HttpContext.Session.GetInt32("UserId");
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            return View(course);
        }

        [HttpPost]
        public IActionResult Enroll(int courseId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (userId == null)
            {
                TempData["ErrorMessage"] = "Please log in or register first to join classes & access learning resources.";
                return RedirectToAction("Login", "Account");
            }

            if (userRole == "Admin")
            {
                TempData["ErrorMessage"] = "⚠️ System Administrators manage courses via the Admin Control Panel and cannot enroll as students.";
                return RedirectToAction("Index", "Admin");
            }

            _db.EnrollStudent(userId.Value, courseId);
            TempData["SuccessMessage"] = "🎉 You have successfully joined the class! All course resources, labs, and certificates are unlocked on your dashboard.";
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public IActionResult PostDiscussion(int courseId, string message)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userName = HttpContext.Session.GetString("UserName");

            if (userId == null || string.IsNullOrEmpty(userName))
            {
                TempData["ErrorMessage"] = "You must be logged in to participate in the student discussion forum.";
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                TempData["ErrorMessage"] = "Discussion message cannot be empty.";
                return RedirectToAction("Details", new { id = courseId });
            }

            _db.AddDiscussionMessage(courseId, userId.Value, userName, message);
            TempData["SuccessMessage"] = "Your discussion post has been published!";
            return RedirectToAction("Details", new { id = courseId });
        }

        [HttpPost]
        public IActionResult SubmitQuiz(int courseId, int score, int totalQuestions)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Please log in to record your quiz attempt and marks.";
                return RedirectToAction("Login", "Account");
            }

            _db.SaveQuizAttempt(userId.Value, courseId, score, totalQuestions);
            TempData["SuccessMessage"] = $"Quiz Submitted! You scored {score} out of {totalQuestions} marks ({((double)score / totalQuestions) * 100:F0}%). Course marked as Completed!";
            return RedirectToAction("Details", new { id = courseId });
        }
    }
}
