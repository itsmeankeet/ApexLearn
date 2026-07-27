namespace ApexLearn.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Level { get; set; } = "Beginner";
        public string Instructor { get; set; } = "APU Faculty";
        public string ImageUrl { get; set; } = "https://picsum.photos/id/180/600/400";
        public string VideoUrl { get; set; } = "https://www.youtube.com/embed/dQw4w9WgXcQ";
        public string PdfUrl { get; set; } = "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf";
        public string CodeUrl { get; set; } = "https://github.com/apu-samples/code-package.zip";

        // 5 CONFIGURED QUIZ QUESTIONS
        public string QuizQuestion1 { get; set; } = "Which subfield of AI enables systems to learn from data without explicit programming?";
        public string QuizOption1A { get; set; } = "Machine Learning (ML)";
        public string QuizOption1B { get; set; } = "Compiler Design";
        public string QuizOption1C { get; set; } = "Relational Database";
        public string QuizCorrect1 { get; set; } = "A";

        public string QuizQuestion2 { get; set; } = "Which algorithm is widely used to train artificial neural networks?";
        public string QuizOption2A { get; set; } = "Binary Search";
        public string QuizOption2B { get; set; } = "Backpropagation";
        public string QuizOption2C { get; set; } = "Bubble Sort";
        public string QuizCorrect2 { get; set; } = "B";

        public string QuizQuestion3 { get; set; } = "What AI technology enables computers to understand and generate human language?";
        public string QuizOption3A { get; set; } = "Computer Vision (CV)";
        public string QuizOption3B { get; set; } = "Natural Language Processing (NLP)";
        public string QuizOption3C { get; set; } = "Database Normalization";
        public string QuizCorrect3 { get; set; } = "B";

        public string QuizQuestion4 { get; set; } = "Training an AI model using labeled datasets with known input-output pairs is:";
        public string QuizOption4A { get; set; } = "Supervised Learning";
        public string QuizOption4B { get; set; } = "Unsupervised Clustering";
        public string QuizOption4C { get; set; } = "Random Hash Generation";
        public string QuizCorrect4 { get; set; } = "A";

        public string QuizQuestion5 { get; set; } = "What does the Turing Test evaluate in computer science?";
        public string QuizOption5A { get; set; } = "Maximum GPU clock speed";
        public string QuizOption5B { get; set; } = "Machine intelligence equivalent to a human";
        public string QuizOption5C { get; set; } = "SQL database encryption strength";
        public string QuizCorrect5 { get; set; } = "B";

        public int DurationMinutes { get; set; } = 120;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
