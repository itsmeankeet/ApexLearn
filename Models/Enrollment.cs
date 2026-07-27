namespace ApexLearn.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int ProgressPercentage { get; set; } = 0;
        public string Status { get; set; } = "In Progress"; // In Progress, Completed
        public DateTime EnrolledAt { get; set; } = DateTime.Now;
    }

    public class QuizAttempt
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime AttemptedAt { get; set; } = DateTime.Now;
    }
}
