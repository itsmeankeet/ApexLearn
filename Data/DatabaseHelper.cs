using System.Data;
using Microsoft.Data.Sqlite;
using ApexLearn.Models;

namespace ApexLearn.Data
{
    public class Discussion
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime PostedAt { get; set; } = DateTime.Now;
    }

    public class DatabaseHelper
    {
        private readonly string _connectionString = "Data Source=apexlearn.db";

        public DatabaseHelper()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var createUsersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Email TEXT UNIQUE NOT NULL,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL DEFAULT 'Student',
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );";

            var createCoursesTable = @"
                CREATE TABLE IF NOT EXISTS Courses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    Level TEXT NOT NULL,
                    Instructor TEXT NOT NULL,
                    ImageUrl TEXT DEFAULT 'https://picsum.photos/id/180/600/400',
                    VideoUrl TEXT NOT NULL,
                    PdfUrl TEXT DEFAULT 'https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf',
                    CodeUrl TEXT DEFAULT 'https://github.com/apu-samples/code-package.zip',
                    QuizQuestion1 TEXT, QuizOption1A TEXT, QuizOption1B TEXT, QuizOption1C TEXT, QuizCorrect1 TEXT,
                    QuizQuestion2 TEXT, QuizOption2A TEXT, QuizOption2B TEXT, QuizOption2C TEXT, QuizCorrect2 TEXT,
                    QuizQuestion3 TEXT, QuizOption3A TEXT, QuizOption3B TEXT, QuizOption3C TEXT, QuizCorrect3 TEXT,
                    QuizQuestion4 TEXT, QuizOption4A TEXT, QuizOption4B TEXT, QuizOption4C TEXT, QuizCorrect4 TEXT,
                    QuizQuestion5 TEXT, QuizOption5A TEXT, QuizOption5B TEXT, QuizOption5C TEXT, QuizCorrect5 TEXT,
                    DurationMinutes INTEGER DEFAULT 120,
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );";

            var createEnrollmentsTable = @"
                CREATE TABLE IF NOT EXISTS Enrollments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    CourseId INTEGER NOT NULL,
                    ProgressPercentage INTEGER DEFAULT 0,
                    Status TEXT DEFAULT 'In Progress',
                    EnrolledAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY(UserId) REFERENCES Users(Id),
                    FOREIGN KEY(CourseId) REFERENCES Courses(Id)
                );";

            var createQuizAttemptsTable = @"
                CREATE TABLE IF NOT EXISTS QuizAttempts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    CourseId INTEGER NOT NULL,
                    Score INTEGER NOT NULL,
                    TotalQuestions INTEGER NOT NULL,
                    AttemptedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );";

            var createDiscussionsTable = @"
                CREATE TABLE IF NOT EXISTS Discussions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CourseId INTEGER NOT NULL,
                    UserId INTEGER NOT NULL,
                    UserName TEXT NOT NULL,
                    Message TEXT NOT NULL,
                    PostedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );";

            using (var cmd = new SqliteCommand(createUsersTable, connection)) cmd.ExecuteNonQuery();
            using (var cmd = new SqliteCommand(createCoursesTable, connection)) cmd.ExecuteNonQuery();
            using (var cmd = new SqliteCommand(createEnrollmentsTable, connection)) cmd.ExecuteNonQuery();
            using (var cmd = new SqliteCommand(createQuizAttemptsTable, connection)) cmd.ExecuteNonQuery();
            using (var cmd = new SqliteCommand(createDiscussionsTable, connection)) cmd.ExecuteNonQuery();

            AddMissingColumns(connection);
            SeedInitialData(connection);
        }

        private void AddMissingColumns(SqliteConnection connection)
        {
            var columns = new[]
            {
                "ALTER TABLE Courses ADD COLUMN QuizQuestion1 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption1A TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption1B TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption1C TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizCorrect1 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizQuestion2 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption2A TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption2B TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption2C TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizCorrect2 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizQuestion3 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption3A TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption3B TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption3C TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizCorrect3 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizQuestion4 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption4A TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption4B TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption4C TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizCorrect4 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizQuestion5 TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption5A TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption5B TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizOption5C TEXT;",
                "ALTER TABLE Courses ADD COLUMN QuizCorrect5 TEXT;"
            };

            foreach (var sql in columns)
            {
                try
                {
                    using var cmd = new SqliteCommand(sql, connection);
                    cmd.ExecuteNonQuery();
                }
                catch { }
            }
        }

        private void SeedInitialData(SqliteConnection connection)
        {
            var checkAdmin = "SELECT COUNT(*) FROM Users WHERE Role = 'Admin';";
            using var countCmd = new SqliteCommand(checkAdmin, connection);
            var adminCount = Convert.ToInt32(countCmd.ExecuteScalar());

            if (adminCount == 0)
            {
                var seedAdmin = @"INSERT INTO Users (FullName, Email, Password, Role) VALUES ('System Administrator', 'admin@apu.edu.my', 'Admin123!', 'Admin');";
                using (var adminCmd = new SqliteCommand(seedAdmin, connection)) adminCmd.ExecuteNonQuery();

                var seedStudent = @"INSERT INTO Users (FullName, Email, Password, Role) VALUES ('Anil Student', 'anil@mail.com', 'Student123!', 'Student');";
                using (var studentCmd = new SqliteCommand(seedStudent, connection)) studentCmd.ExecuteNonQuery();

                var seedCourses = @"
                INSERT INTO Courses (Title, Category, Description, Level, Instructor, ImageUrl, VideoUrl, PdfUrl, CodeUrl, 
                QuizQuestion1, QuizOption1A, QuizOption1B, QuizOption1C, QuizCorrect1,
                QuizQuestion2, QuizOption2A, QuizOption2B, QuizOption2C, QuizCorrect2,
                QuizQuestion3, QuizOption3A, QuizOption3B, QuizOption3C, QuizCorrect3,
                QuizQuestion4, QuizOption4A, QuizOption4B, QuizOption4C, QuizCorrect4,
                QuizQuestion5, QuizOption5A, QuizOption5B, QuizOption5C, QuizCorrect5, DurationMinutes) VALUES
                ('Artificial Intelligence & Deep Learning Fundamentals', 'Artificial Intelligence', 'Artificial Intelligence (AI) empowers modern software to analyze large datasets, recognize patterns, and make intelligent decisions autonomously. This course covers Machine Learning, Deep Neural Networks, NLP, and practical AI development.', 'Intermediate', 'Dr. Alan Turing', 'https://picsum.photos/id/201/600/400', 'https://www.youtube.com/embed/dQw4w9WgXcQ', 'https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf', 'https://github.com/apu-samples/code-package.zip', 
                'Which subfield of AI enables systems to learn from data without explicit programming?', 'Machine Learning (ML)', 'Compiler Design', 'Relational Database', 'A',
                'Which algorithm is widely used to train artificial neural networks?', 'Binary Search', 'Backpropagation', 'Bubble Sort', 'B',
                'What AI technology enables computers to understand and generate human language?', 'Computer Vision (CV)', 'Natural Language Processing (NLP)', 'Database Normalization', 'B',
                'Training an AI model using labeled datasets with known input-output pairs is:', 'Supervised Learning', 'Unsupervised Clustering', 'Random Hash Generation', 'A',
                'What does the Turing Test evaluate in computer science?', 'Maximum GPU clock speed', 'Machine intelligence equivalent to a human', 'SQL database encryption strength', 'B', 160),

                ('Full-Stack Web Development with C# & ASP.NET', 'Web Development', 'Master modern web app development using C#, HTML5, CSS3, and SQL database integration.', 'Intermediate', 'Dr. Sarah Connor', 'https://picsum.photos/id/1/600/400', 'https://www.youtube.com/embed/dQw4w9WgXcQ', 'https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf', 'https://github.com/apu-samples/code-package.zip', 
                'Which HTML5 tag represents an independent piece of content?', '<div>', '<article>', '<span>', 'B',
                'Which SQL keyword adds new records to a table?', 'ADD RECORD', 'INSERT INTO', 'UPDATE TABLE', 'B',
                'Which CSS method applies styles directly to an element tag?', 'External CSS', 'Internal CSS', 'Inline Style', 'C',
                'Client-side form validation is primarily used for:', 'Instant user feedback & reducing server requests', 'Database creation', 'Compiling C#', 'A',
                'Which C# ADO.NET method executes INSERT/UPDATE/DELETE queries?', 'ExecuteReader()', 'ExecuteNonQuery()', 'ExecuteScalar()', 'B', 180),

                ('Responsive Frontend UI/UX Design with Bootstrap 5', 'UI/UX Design', 'Learn modern CSS layouts, responsive design grids, and interactive client-side form validation.', 'Beginner', 'Prof. Alex Mercer', 'https://picsum.photos/id/180/600/400', 'https://www.youtube.com/embed/dQw4w9WgXcQ', 'https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf', 'https://github.com/apu-samples/code-package.zip', 
                'Which CSS property creates glassmorphism blur effects?', 'filter', 'backdrop-filter', 'blur-box', 'B',
                'Bootstrap 5 uses a grid system with how many columns?', '10 Columns', '12 Columns', '16 Columns', 'B',
                'Which Bootstrap class makes images responsive?', 'img-responsive', 'img-fluid', 'img-flex', 'B',
                'What does UX stand for in digital design?', 'User Xerox', 'User Experience', 'User Extension', 'B',
                'Which HTML tag is used to link external CSS stylesheets?', '<style>', '<link>', '<script>', 'B', 120);";
                using (var courseCmd = new SqliteCommand(seedCourses, connection)) courseCmd.ExecuteNonQuery();

                var seedEnrollment = @"INSERT INTO Enrollments (UserId, CourseId, ProgressPercentage, Status) VALUES (2, 1, 45, 'In Progress');";
                using (var enrollCmd = new SqliteCommand(seedEnrollment, connection)) enrollCmd.ExecuteNonQuery();
            }
        }

        public List<string> GetCategories()
        {
            var list = new List<string>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "SELECT DISTINCT Category FROM Courses WHERE Category IS NOT NULL AND Category != '' ORDER BY Category ASC;";
            using var cmd = new SqliteCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(reader.GetString(0));
            }
            return list;
        }

        public bool RegisterUser(User user)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "INSERT INTO Users (FullName, Email, Password, Role) VALUES (@FullName, @Email, @Password, @Role);";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            return cmd.ExecuteNonQuery() > 0;
        }

        public User? AuthenticateUser(string email, string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "SELECT Id, FullName, Email, Password, Role, CreatedAt FROM Users WHERE Email = @Email AND Password = @Password;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Password = reader.GetString(3),
                    Role = reader.GetString(4),
                    CreatedAt = reader.GetDateTime(5)
                };
            }
            return null;
        }

        public List<Course> GetAllCourses(string? category = null, string? search = null)
        {
            var courses = new List<Course>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var sql = "SELECT * FROM Courses WHERE 1=1";
            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                sql += " AND Category = @Category";
            }
            if (!string.IsNullOrEmpty(search))
            {
                sql += " AND (Title LIKE @Search OR Description LIKE @Search OR Category LIKE @Search)";
            }

            using var cmd = new SqliteCommand(sql, connection);
            if (!string.IsNullOrEmpty(category) && category != "All") cmd.Parameters.AddWithValue("@Category", category);
            if (!string.IsNullOrEmpty(search)) cmd.Parameters.AddWithValue("@Search", $"%{search}%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                courses.Add(MapCourse(reader));
            }
            return courses;
        }

        public Course? GetCourseById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "SELECT * FROM Courses WHERE Id = @Id;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapCourse(reader);
            }
            return null;
        }

        private Course MapCourse(SqliteDataReader reader)
        {
            var defaultImg = "https://picsum.photos/id/180/600/400";
            var rawImg = GetSafeString(reader, "ImageUrl");
            var finalImg = (string.IsNullOrWhiteSpace(rawImg) || rawImg.Length < 5) ? defaultImg : rawImg;

            var title = GetSafeString(reader, "Title");
            var category = GetSafeString(reader, "Category");

            // Category & Topic-Specific Fallback Question Generator
            string q1, o1a, o1b, o1c, c1;
            string q2, o2a, o2b, o2c, c2;
            string q3, o3a, o3b, o3c, c3;
            string q4, o4a, o4b, o4c, c4;
            string q5, o5a, o5b, o5c, c5;

            if (category.Contains("Web") || title.Contains("Web") || title.Contains("C#"))
            {
                q1 = "Which HTML5 tag represents an independent piece of content?"; o1a = "<div>"; o1b = "<article>"; o1c = "<span>"; c1 = "B";
                q2 = "Which SQL keyword adds new records to a table?"; o2a = "ADD RECORD"; o2b = "INSERT INTO"; o2c = "UPDATE TABLE"; c2 = "B";
                q3 = "Which CSS method applies styles directly to an element tag?"; o3a = "External CSS"; o3b = "Internal CSS"; o3c = "Inline Style"; c3 = "C";
                q4 = "Client-side form validation is primarily used for:"; o4a = "Instant user feedback & reducing server requests"; o4b = "Database creation"; o4c = "Compiling C#"; c4 = "A";
                q5 = "Which C# ADO.NET method executes INSERT/UPDATE/DELETE queries?"; o5a = "ExecuteReader()"; o5b = "ExecuteNonQuery()"; o5c = "ExecuteScalar()"; c5 = "B";
            }
            else if (category.Contains("UI") || category.Contains("Design") || title.Contains("Bootstrap"))
            {
                q1 = "Which CSS property creates glassmorphism blur effects?"; o1a = "filter"; o1b = "backdrop-filter"; o1c = "blur-box"; c1 = "B";
                q2 = "Bootstrap 5 uses a grid system with how many columns?"; o2a = "10 Columns"; o2b = "12 Columns"; o2c = "16 Columns"; c2 = "B";
                q3 = "Which Bootstrap class makes images responsive?"; o3a = "img-responsive"; o3b = "img-fluid"; o3c = "img-flex"; c3 = "B";
                q4 = "What does UX stand for in digital design?"; o4a = "User Xerox"; o4b = "User Experience"; o4c = "User Extension"; c4 = "B";
                q5 = "Which HTML tag is used to link external CSS stylesheets?"; o5a = "<style>"; o5b = "<link>"; o5c = "<script>"; c5 = "B";
            }
            else if (category.Contains("Database") || title.Contains("SQL") || title.Contains("Database"))
            {
                q1 = "Which SQL clause filters records based on specified conditions?"; o1a = "WHERE"; o1b = "ORDER BY"; o1c = "GROUP BY"; c1 = "A";
                q2 = "In a relational database, a Primary Key column must always be:"; o2a = "Text format only"; o2b = "Unique and Non-Null"; o2c = "Duplicate allowed"; c2 = "B";
                q3 = "What database process eliminates redundant data and anomalies?"; o3a = "Defragmentation"; o3b = "Normalization"; o3c = "Compilation"; c3 = "B";
                q4 = "Which SQL command modifies existing records in a table?"; o4a = "ALTER TABLE"; o4b = "CHANGE"; o4c = "UPDATE"; c4 = "C";
                q5 = "Which SQL JOIN returns only records matching in both tables?"; o5a = "INNER JOIN"; o5b = "FULL OUTER JOIN"; o5c = "CROSS JOIN"; c5 = "A";
            }
            else if (category.Contains("Cyber") || title.Contains("Security") || title.Contains("Defense"))
            {
                q1 = "Which encryption technique uses a public key and private key pair?"; o1a = "Asymmetric Encryption"; o1b = "Symmetric Hashing"; o1c = "Caesar Cipher"; c1 = "A";
                q2 = "What security attack tricks users into revealing confidential passwords?"; o2a = "Buffer Overflow"; o2b = "Phishing"; o2c = "SQL Injection"; c2 = "B";
                q3 = "What does HTTPS stand for in secure web browsing?"; o3a = "Hypertext Transfer Private System"; o3b = "Hypertext Transfer Protocol Secure"; o3c = "High Tech Protocol System"; c3 = "B";
                q4 = "A network firewall's primary purpose is to:"; o4a = "Filter incoming and outgoing network traffic"; o4b = "Increase internet speed"; o4c = "Store database backups"; c4 = "A";
                q5 = "Which cryptographic hash function is widely used for data integrity?"; o5a = "Base64"; o5b = "SHA-256"; o5c = "UTF-8"; c5 = "B";
            }
            else if (category.Contains("Cloud") || title.Contains("DevOps") || title.Contains("Docker"))
            {
                q1 = "Which cloud deployment model serves a single exclusive organization?"; o1a = "Private Cloud"; o1b = "Public Cloud"; o1c = "Community Cloud"; c1 = "A";
                q2 = "Which containerization tool packages apps into isolated containers?"; o2a = "VirtualBox"; o2b = "Docker"; o2c = "Apache Server"; c2 = "B";
                q3 = "Which AWS cloud service provides scalable virtual servers?"; o3a = "Amazon S3"; o3b = "Amazon EC2"; o3c = "Amazon DynamoDB"; c3 = "B";
                q4 = "What cloud concept automatically adjusts resources during traffic spikes?"; o4a = "Auto-Scaling"; o4b = "Manual Provisioning"; o4c = "Hardcoded Threading"; c4 = "A";
                q5 = "The practice of continuously testing and deploying software updates is:"; o5a = "Waterfall Methodology"; o5b = "CI/CD Pipeline"; o5c = "Manual Batching"; c5 = "B";
            }
            else
            {
                // Default AI & Machine Learning Quiz Questions
                q1 = "Which subfield of AI enables systems to learn from data?"; o1a = "Machine Learning (ML)"; o1b = "Compiler Design"; o1c = "Relational Database"; c1 = "A";
                q2 = "Which algorithm is widely used to train neural networks?"; o2a = "Binary Search"; o2b = "Backpropagation"; o2c = "Bubble Sort"; c2 = "B";
                q3 = "What technology processes and generates human language?"; o3a = "Computer Vision"; o3b = "Natural Language Processing (NLP)"; o3c = "Database Normalization"; c3 = "B";
                q4 = "Training an AI model using labeled datasets is called:"; o4a = "Supervised Learning"; o4b = "Unsupervised Clustering"; o4c = "Random Hash Generation"; c4 = "A";
                q5 = "What does the Turing Test evaluate in computer science?"; o5a = "GPU Clock Speed"; o5b = "Machine intelligence equivalent to human"; o5c = "SQL Encryption"; c5 = "B";
            }

            return new Course
            {
                Id = Convert.ToInt32(reader["Id"]),
                Title = title,
                Category = category,
                Description = GetSafeString(reader, "Description"),
                Level = GetSafeString(reader, "Level"),
                Instructor = GetSafeString(reader, "Instructor"),
                ImageUrl = finalImg,
                VideoUrl = GetSafeString(reader, "VideoUrl", "https://www.youtube.com/embed/dQw4w9WgXcQ"),
                PdfUrl = GetSafeString(reader, "PdfUrl", "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf"),
                CodeUrl = GetSafeString(reader, "CodeUrl", "https://github.com/apu-samples/code-package.zip"),

                QuizQuestion1 = GetSafeString(reader, "QuizQuestion1", q1),
                QuizOption1A = GetSafeString(reader, "QuizOption1A", o1a),
                QuizOption1B = GetSafeString(reader, "QuizOption1B", o1b),
                QuizOption1C = GetSafeString(reader, "QuizOption1C", o1c),
                QuizCorrect1 = GetSafeString(reader, "QuizCorrect1", c1),

                QuizQuestion2 = GetSafeString(reader, "QuizQuestion2", q2),
                QuizOption2A = GetSafeString(reader, "QuizOption2A", o2a),
                QuizOption2B = GetSafeString(reader, "QuizOption2B", o2b),
                QuizOption2C = GetSafeString(reader, "QuizOption2C", o2c),
                QuizCorrect2 = GetSafeString(reader, "QuizCorrect2", c2),

                QuizQuestion3 = GetSafeString(reader, "QuizQuestion3", q3),
                QuizOption3A = GetSafeString(reader, "QuizOption3A", o3a),
                QuizOption3B = GetSafeString(reader, "QuizOption3B", o3b),
                QuizOption3C = GetSafeString(reader, "QuizOption3C", o3c),
                QuizCorrect3 = GetSafeString(reader, "QuizCorrect3", c3),

                QuizQuestion4 = GetSafeString(reader, "QuizQuestion4", q4),
                QuizOption4A = GetSafeString(reader, "QuizOption4A", o4a),
                QuizOption4B = GetSafeString(reader, "QuizOption4B", o4b),
                QuizOption4C = GetSafeString(reader, "QuizOption4C", o4c),
                QuizCorrect4 = GetSafeString(reader, "QuizCorrect4", c4),

                QuizQuestion5 = GetSafeString(reader, "QuizQuestion5", q5),
                QuizOption5A = GetSafeString(reader, "QuizOption5A", o5a),
                QuizOption5B = GetSafeString(reader, "QuizOption5B", o5b),
                QuizOption5C = GetSafeString(reader, "QuizOption5C", o5c),
                QuizCorrect5 = GetSafeString(reader, "QuizCorrect5", c5),

                DurationMinutes = Convert.ToInt32(reader["DurationMinutes"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }

        private string GetSafeString(SqliteDataReader reader, string columnName, string fallback = "")
        {
            try
            {
                var ordinal = reader.GetOrdinal(columnName);
                if (!reader.IsDBNull(ordinal))
                {
                    var val = reader.GetString(ordinal);
                    if (!string.IsNullOrWhiteSpace(val)) return val;
                }
            }
            catch { }
            return fallback;
        }

        public bool AddCourse(Course course)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = @"INSERT INTO Courses (Title, Category, Description, Level, Instructor, ImageUrl, VideoUrl, PdfUrl, CodeUrl, 
                        QuizQuestion1, QuizOption1A, QuizOption1B, QuizOption1C, QuizCorrect1,
                        QuizQuestion2, QuizOption2A, QuizOption2B, QuizOption2C, QuizCorrect2,
                        QuizQuestion3, QuizOption3A, QuizOption3B, QuizOption3C, QuizCorrect3,
                        QuizQuestion4, QuizOption4A, QuizOption4B, QuizOption4C, QuizCorrect4,
                        QuizQuestion5, QuizOption5A, QuizOption5B, QuizOption5C, QuizCorrect5, DurationMinutes) 
                        VALUES (@Title, @Category, @Description, @Level, @Instructor, @ImageUrl, @VideoUrl, @PdfUrl, @CodeUrl,
                        @Q1, @Q1A, @Q1B, @Q1C, @C1,
                        @Q2, @Q2A, @Q2B, @Q2C, @C2,
                        @Q3, @Q3A, @Q3B, @Q3C, @C3,
                        @Q4, @Q4A, @Q4B, @Q4C, @C4,
                        @Q5, @Q5A, @Q5B, @Q5C, @C5, @DurationMinutes);";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Title", course.Title);
            cmd.Parameters.AddWithValue("@Category", course.Category);
            cmd.Parameters.AddWithValue("@Description", course.Description);
            cmd.Parameters.AddWithValue("@Level", course.Level);
            cmd.Parameters.AddWithValue("@Instructor", course.Instructor);
            cmd.Parameters.AddWithValue("@ImageUrl", string.IsNullOrWhiteSpace(course.ImageUrl) ? "https://picsum.photos/id/180/600/400" : course.ImageUrl);
            cmd.Parameters.AddWithValue("@VideoUrl", string.IsNullOrWhiteSpace(course.VideoUrl) ? "https://www.youtube.com/embed/dQw4w9WgXcQ" : course.VideoUrl);
            cmd.Parameters.AddWithValue("@PdfUrl", string.IsNullOrWhiteSpace(course.PdfUrl) ? "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf" : course.PdfUrl);
            cmd.Parameters.AddWithValue("@CodeUrl", string.IsNullOrWhiteSpace(course.CodeUrl) ? "https://github.com/apu-samples/code-package.zip" : course.CodeUrl);

            cmd.Parameters.AddWithValue("@Q1", course.QuizQuestion1); cmd.Parameters.AddWithValue("@Q1A", course.QuizOption1A); cmd.Parameters.AddWithValue("@Q1B", course.QuizOption1B); cmd.Parameters.AddWithValue("@Q1C", course.QuizOption1C); cmd.Parameters.AddWithValue("@C1", course.QuizCorrect1);
            cmd.Parameters.AddWithValue("@Q2", course.QuizQuestion2); cmd.Parameters.AddWithValue("@Q2A", course.QuizOption2A); cmd.Parameters.AddWithValue("@Q2B", course.QuizOption2B); cmd.Parameters.AddWithValue("@Q2C", course.QuizOption2C); cmd.Parameters.AddWithValue("@C2", course.QuizCorrect2);
            cmd.Parameters.AddWithValue("@Q3", course.QuizQuestion3); cmd.Parameters.AddWithValue("@Q3A", course.QuizOption3A); cmd.Parameters.AddWithValue("@Q3B", course.QuizOption3B); cmd.Parameters.AddWithValue("@Q3C", course.QuizOption3C); cmd.Parameters.AddWithValue("@C3", course.QuizCorrect3);
            cmd.Parameters.AddWithValue("@Q4", course.QuizQuestion4); cmd.Parameters.AddWithValue("@Q4A", course.QuizOption4A); cmd.Parameters.AddWithValue("@Q4B", course.QuizOption4B); cmd.Parameters.AddWithValue("@Q4C", course.QuizOption4C); cmd.Parameters.AddWithValue("@C4", course.QuizCorrect4);
            cmd.Parameters.AddWithValue("@Q5", course.QuizQuestion5); cmd.Parameters.AddWithValue("@Q5A", course.QuizOption5A); cmd.Parameters.AddWithValue("@Q5B", course.QuizOption5B); cmd.Parameters.AddWithValue("@Q5C", course.QuizOption5C); cmd.Parameters.AddWithValue("@C5", course.QuizCorrect5);

            cmd.Parameters.AddWithValue("@DurationMinutes", course.DurationMinutes);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateCourse(Course course)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = @"UPDATE Courses SET 
                        Title = @Title, Category = @Category, Description = @Description, Level = @Level, Instructor = @Instructor, ImageUrl = @ImageUrl, VideoUrl = @VideoUrl, PdfUrl = @PdfUrl, CodeUrl = @CodeUrl,
                        QuizQuestion1 = @Q1, QuizOption1A = @Q1A, QuizOption1B = @Q1B, QuizOption1C = @Q1C, QuizCorrect1 = @C1,
                        QuizQuestion2 = @Q2, QuizOption2A = @Q2A, QuizOption2B = @Q2B, QuizOption2C = @Q2C, QuizCorrect2 = @C2,
                        QuizQuestion3 = @Q3, QuizOption3A = @Q3A, QuizOption3B = @Q3B, QuizOption3C = @Q3C, QuizCorrect3 = @C3,
                        QuizQuestion4 = @Q4, QuizOption4A = @Q4A, QuizOption4B = @Q4B, QuizOption4C = @Q4C, QuizCorrect4 = @C4,
                        QuizQuestion5 = @Q5, QuizOption5A = @Q5A, QuizOption5B = @Q5B, QuizOption5C = @Q5C, QuizCorrect5 = @C5,
                        DurationMinutes = @DurationMinutes 
                        WHERE Id = @Id;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", course.Id);
            cmd.Parameters.AddWithValue("@Title", course.Title);
            cmd.Parameters.AddWithValue("@Category", course.Category);
            cmd.Parameters.AddWithValue("@Description", course.Description);
            cmd.Parameters.AddWithValue("@Level", course.Level);
            cmd.Parameters.AddWithValue("@Instructor", course.Instructor);
            cmd.Parameters.AddWithValue("@ImageUrl", string.IsNullOrWhiteSpace(course.ImageUrl) ? "https://picsum.photos/id/180/600/400" : course.ImageUrl);
            cmd.Parameters.AddWithValue("@VideoUrl", course.VideoUrl);
            cmd.Parameters.AddWithValue("@PdfUrl", course.PdfUrl);
            cmd.Parameters.AddWithValue("@CodeUrl", course.CodeUrl);

            cmd.Parameters.AddWithValue("@Q1", course.QuizQuestion1); cmd.Parameters.AddWithValue("@Q1A", course.QuizOption1A); cmd.Parameters.AddWithValue("@Q1B", course.QuizOption1B); cmd.Parameters.AddWithValue("@Q1C", course.QuizOption1C); cmd.Parameters.AddWithValue("@C1", course.QuizCorrect1);
            cmd.Parameters.AddWithValue("@Q2", course.QuizQuestion2); cmd.Parameters.AddWithValue("@Q2A", course.QuizOption2A); cmd.Parameters.AddWithValue("@Q2B", course.QuizOption2B); cmd.Parameters.AddWithValue("@Q2C", course.QuizOption2C); cmd.Parameters.AddWithValue("@C2", course.QuizCorrect2);
            cmd.Parameters.AddWithValue("@Q3", course.QuizQuestion3); cmd.Parameters.AddWithValue("@Q3A", course.QuizOption3A); cmd.Parameters.AddWithValue("@Q3B", course.QuizOption3B); cmd.Parameters.AddWithValue("@Q3C", course.QuizOption3C); cmd.Parameters.AddWithValue("@C3", course.QuizCorrect3);
            cmd.Parameters.AddWithValue("@Q4", course.QuizQuestion4); cmd.Parameters.AddWithValue("@Q4A", course.QuizOption4A); cmd.Parameters.AddWithValue("@Q4B", course.QuizOption4B); cmd.Parameters.AddWithValue("@Q4C", course.QuizOption4C); cmd.Parameters.AddWithValue("@C4", course.QuizCorrect4);
            cmd.Parameters.AddWithValue("@Q5", course.QuizQuestion5); cmd.Parameters.AddWithValue("@Q5A", course.QuizOption5A); cmd.Parameters.AddWithValue("@Q5B", course.QuizOption5B); cmd.Parameters.AddWithValue("@Q5C", course.QuizOption5C); cmd.Parameters.AddWithValue("@C5", course.QuizCorrect5);

            cmd.Parameters.AddWithValue("@DurationMinutes", course.DurationMinutes);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCourse(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using (var cmd1 = new SqliteCommand("DELETE FROM Enrollments WHERE CourseId = @CourseId;", connection))
            {
                cmd1.Parameters.AddWithValue("@CourseId", id);
                cmd1.ExecuteNonQuery();
            }

            var sql = "DELETE FROM Courses WHERE Id = @Id;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Enrollment> GetUserEnrollments(int userId)
        {
            var enrollments = new List<Enrollment>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = @"SELECT e.Id, e.UserId, e.CourseId, c.Title, c.Category, e.ProgressPercentage, e.Status, e.EnrolledAt 
                        FROM Enrollments e
                        JOIN Courses c ON e.CourseId = c.Id
                        WHERE e.UserId = @UserId;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                enrollments.Add(new Enrollment
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    CourseId = reader.GetInt32(2),
                    CourseTitle = reader.GetString(3),
                    Category = reader.GetString(4),
                    ProgressPercentage = reader.GetInt32(5),
                    Status = reader.GetString(6),
                    EnrolledAt = reader.GetDateTime(7)
                });
            }
            return enrollments;
        }

        public bool EnrollStudent(int userId, int courseId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            
            var checkSql = "SELECT COUNT(*) FROM Enrollments WHERE UserId = @UserId AND CourseId = @CourseId;";
            using var checkCmd = new SqliteCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("@UserId", userId);
            checkCmd.Parameters.AddWithValue("@CourseId", courseId);
            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0) return true;

            var sql = "INSERT INTO Enrollments (UserId, CourseId, ProgressPercentage, Status) VALUES (@UserId, @CourseId, 0, 'In Progress');";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public int GetHighestQuizScore(int userId, int courseId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "SELECT MAX(Score) FROM QuizAttempts WHERE UserId = @UserId AND CourseId = @CourseId;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            var result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }
            return 0;
        }

        public bool UpdateUserProfile(int userId, string fullName, string email)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "UPDATE Users SET FullName = @FullName, Email = @Email WHERE Id = @Id;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", userId);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Email", email);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UnenrollCourse(int enrollmentId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "DELETE FROM Enrollments WHERE Id = @Id;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", enrollmentId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "SELECT Id, FullName, Email, Role, CreatedAt FROM Users;";
            using var cmd = new SqliteCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Role = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                });
            }
            return users;
        }

        public bool DeleteUser(int userId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            
            var delEnroll = "DELETE FROM Enrollments WHERE UserId = @UserId;";
            using (var cmd1 = new SqliteCommand(delEnroll, connection))
            {
                cmd1.Parameters.AddWithValue("@UserId", userId);
                cmd1.ExecuteNonQuery();
            }

            var sql = "DELETE FROM Users WHERE Id = @Id AND Role != 'Admin';";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", userId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool AddDiscussionMessage(int courseId, int userId, string userName, string message)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "INSERT INTO Discussions (CourseId, UserId, UserName, Message) VALUES (@CourseId, @UserId, @UserName, @Message);";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@UserName", userName);
            cmd.Parameters.AddWithValue("@Message", message);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Discussion> GetCourseDiscussions(int courseId)
        {
            var list = new List<Discussion>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "SELECT Id, CourseId, UserId, UserName, Message, PostedAt FROM Discussions WHERE CourseId = @CourseId ORDER BY PostedAt DESC;";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@CourseId", courseId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Discussion
                {
                    Id = reader.GetInt32(0),
                    CourseId = reader.GetInt32(1),
                    UserId = reader.GetInt32(2),
                    UserName = reader.GetString(3),
                    Message = reader.GetString(4),
                    PostedAt = reader.GetDateTime(5)
                });
            }
            return list;
        }

        public bool SaveQuizAttempt(int userId, int courseId, int score, int totalQuestions)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = "INSERT INTO QuizAttempts (UserId, CourseId, Score, TotalQuestions) VALUES (@UserId, @CourseId, @Score, @TotalQuestions);";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            cmd.Parameters.AddWithValue("@Score", score);
            cmd.Parameters.AddWithValue("@TotalQuestions", totalQuestions);

            int percent = totalQuestions > 0 ? (int)Math.Round(((double)score / totalQuestions) * 100) : 0;
            string status = percent >= 80 ? "Completed" : "In Progress";

            var updateProg = "UPDATE Enrollments SET ProgressPercentage = @Percent, Status = @Status WHERE UserId = @UserId AND CourseId = @CourseId;";
            using (var cmdProg = new SqliteCommand(updateProg, connection))
            {
                cmdProg.Parameters.AddWithValue("@Percent", percent);
                cmdProg.Parameters.AddWithValue("@Status", status);
                cmdProg.Parameters.AddWithValue("@UserId", userId);
                cmdProg.Parameters.AddWithValue("@CourseId", courseId);
                cmdProg.ExecuteNonQuery();
            }

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
