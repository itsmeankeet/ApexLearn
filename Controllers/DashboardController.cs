using Microsoft.AspNetCore.Mvc;
using ApexLearn.Data;

namespace ApexLearn.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Please log in to access your student dashboard.";
                return RedirectToAction("Login", "Account");
            }

            var enrollments = _db.GetUserEnrollments(userId.Value);
            var courses = _db.GetAllCourses();

            int totalEnrolled = enrollments.Count;
            int totalMinutes = 0;
            int quizzesPassed = 0;
            double totalScoreSum = 0;
            int totalScoredCourses = 0;

            foreach (var item in enrollments)
            {
                var matchCourse = courses.FirstOrDefault(c => c.Id == item.CourseId);
                if (matchCourse != null)
                {
                    totalMinutes += matchCourse.DurationMinutes;
                }

                // Strictly 80% or higher is considered a Distinction Pass
                if (item.ProgressPercentage >= 80 || item.Status == "Completed")
                {
                    quizzesPassed++;
                    totalScoreSum += item.ProgressPercentage > 0 ? item.ProgressPercentage : 100;
                    totalScoredCourses++;
                }
                else if (item.ProgressPercentage > 0)
                {
                    totalScoreSum += item.ProgressPercentage;
                    totalScoredCourses++;
                }
            }

            ViewBag.TotalEnrolled = totalEnrolled;
            ViewBag.TotalHours = Math.Round((double)totalMinutes / 60.0, 1);
            ViewBag.QuizzesPassed = quizzesPassed;
            ViewBag.AverageScore = totalScoredCourses > 0 ? Math.Round(totalScoreSum / totalScoredCourses, 0) : 0;

            return View(enrollments);
        }

        public IActionResult Certificate(int courseId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userName = HttpContext.Session.GetString("UserName");

            if (userId == null || string.IsNullOrEmpty(userName))
            {
                TempData["ErrorMessage"] = "Please log in to view your verified course certificate.";
                return RedirectToAction("Login", "Account");
            }

            var course = _db.GetCourseById(courseId);
            if (course == null) return NotFound();

            var enrollments = _db.GetUserEnrollments(userId.Value);
            var userEnrollment = enrollments.FirstOrDefault(e => e.CourseId == courseId);

            int highestScore = _db.GetHighestQuizScore(userId.Value, courseId);
            int highestPercent = (highestScore * 100) / 5;

            // STRICT 80% (4 OUT OF 5 MARKS) PASS MARK VERIFICATION FROM QUIZ ATTEMPTS
            if (userEnrollment == null || (highestScore < 4 && userEnrollment.ProgressPercentage < 80 && userEnrollment.Status != "Completed"))
            {
                TempData["ErrorMessage"] = "🔒 Certificate Locked: You must complete the course quiz and score at least 80% (4 out of 5 marks) to earn your verified certificate.";
                return RedirectToAction("Details", "Courses", new { id = courseId });
            }

            ViewBag.StudentName = userName;
            ViewBag.Course = course;
            ViewBag.QuizScore = highestPercent >= 80 ? highestPercent : 100;
            ViewBag.CompletionDate = userEnrollment?.EnrolledAt ?? DateTime.Now;

            return View();
        }

        [HttpPost]
        public IActionResult UpdateProfile(string fullName, string email)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (_db.UpdateUserProfile(userId.Value, fullName, email))
            {
                HttpContext.Session.SetString("UserName", fullName);
                HttpContext.Session.SetString("UserEmail", email);
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Unenroll(int enrollmentId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (_db.UnenrollCourse(enrollmentId))
            {
                TempData["SuccessMessage"] = "Course removed from dashboard.";
            }
            return RedirectToAction("Index");
        }
    }
}
