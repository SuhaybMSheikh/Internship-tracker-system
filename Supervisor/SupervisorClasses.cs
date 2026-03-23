using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Helpers;

namespace InternshipTrackerSystem.Models
{
    // 1️ Supervisor Login
    public class SupervisorLogin
    {
        //public Student Student
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public (int, string)? Authenticate(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.");
                return null;
            }

            string sql = "SELECT SupervisorID, Name FROM Supervisors WHERE Email=@Email AND Password=@Password";
            SqlParameter[] p = {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
                if (dt.Rows.Count > 0)
                {
                    return (Convert.ToInt32(dt.Rows[0]["SupervisorID"]), dt.Rows[0]["Name"].ToString());
                }
                else
                {
                    MessageBox.Show("Invalid email or password.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
                return null;
            }
        }
    }

    // 2️ Report Management
    public class ReportManager
    {
        //public Student Student
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public DataTable LoadReports(int supervisorId)
        {
            string query = @"
                SELECT r.ReportID, s.StudentID, s.Name AS StudentName, r.FilePath, r.Status
                FROM Reports r
                JOIN Students s ON r.StudentID = s.StudentID
                WHERE s.SupervisorID = @supId";
            SqlParameter[] p = { new SqlParameter("@supId", supervisorId) };

            try
            {
                return DatabaseHelper.ExecuteQuery(query, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reports: " + ex.Message);
                return new DataTable();
            }
        }

        public void UpdateReportStatus(int reportId, string newStatus)
        {
            try
            {
                string sql = "UPDATE Reports SET Status=@status WHERE ReportID=@id";
                SqlParameter[] p = {
                    new SqlParameter("@status", newStatus),
                    new SqlParameter("@id", reportId)
                };
                DatabaseHelper.ExecuteNonQuery(sql, p);
                MessageBox.Show("Report " + newStatus + " successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating report status: " + ex.Message);
            }
        }
    }

    // 3️ Progress Monitoring
    public class ProgressManager
    {
        //public Student Student
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public DataTable LoadProgress(int supervisorId)
        {
            string query = @"
                SELECT s.StudentID, s.Name AS StudentName, 
                       a.Status AS ApplicationStatus, 
                       r.Status AS ReportStatus, 
                       e.Score
                FROM Students s
                LEFT JOIN Applications a ON s.StudentID = a.StudentID
                LEFT JOIN Reports r ON s.StudentID = r.StudentID
                LEFT JOIN Evaluations e ON s.StudentID = e.StudentID AND e.SupervisorID=@supId
                WHERE s.SupervisorID=@supId";
            SqlParameter[] p = { new SqlParameter("@supId", supervisorId) };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, p);

                if (!dt.Columns.Contains("Progress"))
                    dt.Columns.Add("Progress", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    string appStatus = (row["ApplicationStatus"] ?? "").ToString().ToLower();
                    string reportStatus = (row["ReportStatus"] ?? "").ToString().ToLower();

                    int progress = 0;
                    if (appStatus == "accepted" && reportStatus == "approved") progress = 100;
                    else if ((appStatus == "accepted" && reportStatus != "approved") ||
                             (reportStatus == "approved" && appStatus != "accepted")) progress = 50;
                    else progress = 0;

                    row["Progress"] = progress + "%";
                }

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading progress: " + ex.Message);
                return new DataTable();
            }
        }
    }

    // 4️ Student Management
    public class StudentManager
    {
        //public Student Student
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public string RegisterStudent(Student student)
        {
            try
            {
                string insertStudent = @"
            INSERT INTO Students (Name, Email, Password, Major, PhoneNumber, SupervisorID, InternshipStatus)
            VALUES (@Name,@Email,@Password,@Major,@PhoneNumber,@SupervisorID,'Applied');
            SELECT SCOPE_IDENTITY();";

                SqlParameter[] p1 = {
                    new SqlParameter("@Name", student.Name),
                    new SqlParameter("@Email", student.Email),
                    new SqlParameter("@Password", student.Password),
                    new SqlParameter("@Major", student.Major),
                    new SqlParameter("@PhoneNumber", student.PhoneNumber),
                    new SqlParameter("@SupervisorID", student.SupervisorID)
                };

                object newIdObj = DatabaseHelper.ExecuteScalar(insertStudent, p1);
                int newStudentId = Convert.ToInt32(newIdObj);

                string insertReport = @"INSERT INTO Reports (StudentID, InternshipID, FilePath, Status) VALUES (@StudentID,NULL,@FilePath,'Pending')";
                SqlParameter[] p2 = {
                    new SqlParameter("@StudentID", newStudentId),
                    new SqlParameter("@FilePath", student.ReportPath ?? (object)DBNull.Value)
                };
                DatabaseHelper.ExecuteNonQuery(insertReport, p2);

                return "Student registered successfully!";
            }
            catch (SqlException ex) when (ex.Number == 2627) // Unique constraint violation
            {
                return "A student with this email already exists.";
            }
            catch (Exception ex)
            {
                return "Error registering student: " + ex.Message;
            }
        }

        public DataTable GetStudentsBySupervisor(int supervisorId)
        {
            string query = "SELECT StudentID, Name, Email, Major FROM Students WHERE SupervisorID=@supId";
            SqlParameter[] p = { new SqlParameter("@supId", supervisorId) };

            try
            {
                return DatabaseHelper.ExecuteQuery(query, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
                return new DataTable();
            }
        }
    }

    // Model: Student
    public class Student
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Major { get; set; }
        public int SupervisorID { get; set; }
        public string ReportPath { get; set; }
    }

    // 5️ Evaluation
    public class EvaluationManager
    {
        public string SaveEvaluation(Evaluation eval)
        {
            try
            {
                string insertQuery = @"
                INSERT INTO Evaluations (SupervisorID, StudentID, Feedback, Score, EvaluationDate)
                VALUES (@supId, @stuId, @feedback, @score, @date)";

                SqlParameter[] parameters = {
                new SqlParameter("@stuId", eval.StudentID),
                new SqlParameter("@supId", eval.SupervisorID),
                new SqlParameter("@feedback", eval.Feedback),
                new SqlParameter("@score", eval.Score),
                new SqlParameter("@date", eval.EvaluationDate)
            };

                DatabaseHelper.ExecuteNonQuery(insertQuery, parameters);
                return "Evaluation saved successfully!";
            }
            catch (Exception ex)
            {
                return "Error saving evaluation: " + ex.Message;
            }
        }

        // Get students assigned to this supervisor
        public DataTable GetStudentsBySupervisor(int supervisorId)
        {
            string query = "SELECT StudentID, Name FROM Students WHERE SupervisorID=@supId";
            SqlParameter[] p = { new SqlParameter("@supId", supervisorId) };

            try
            {
                return DatabaseHelper.ExecuteQuery(query, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
                return new DataTable();
            }
        }
    }

    public class Evaluation
    {
        public int SupervisorID { get; set; }
        public int StudentID { get; set; }
        public string Feedback { get; set; }
        public int Score { get; set; }
        public DateTime EvaluationDate { get; set; }


        //public Student Student
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}
    }

    // 6️ Evaluation Viewer
    public class EvaluationViewer
    {
        //public Evaluation Evaluation
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public DataTable LoadEvaluations(int supervisorId)
        {
            string query = @"
                SELECT e.EvaluationID,
                       s.Name AS Student,
                       e.Score,
                       e.Feedback,
                       e.EvaluationDate
                FROM Evaluations e
                JOIN Students s ON e.StudentID = s.StudentID
                WHERE e.SupervisorID=@supId
                ORDER BY e.EvaluationDate DESC";
            SqlParameter[] p = { new SqlParameter("@supId", supervisorId) };

            try
            {
                return DatabaseHelper.ExecuteQuery(query, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading evaluations: " + ex.Message);
                return new DataTable();
            }
        }
    }

    public class LogbookViewer
    {
        public DataTable LoadLogbooks(int studentId, int supervisorId)
        {
            string query = @"
            SELECT 
                S.StudentID,
                S.Name AS StudentName,
                L.WeekNumber,
                L.Notes,
                I.Title AS InternshipTitle,
                L.FilePath,
                L.SubmittedDate
            FROM Logbooks L
            JOIN Internships I ON L.InternshipID = I.InternshipID
            JOIN Students S ON L.StudentID = S.StudentID
            WHERE I.SupervisorID = @supId
            ORDER BY S.StudentID, L.WeekNumber ASC;";
            SqlParameter[] p = {
                new SqlParameter("@stuId", studentId),
                new SqlParameter("@supId", supervisorId)
            };

            try
            {
                return DatabaseHelper.ExecuteQuery(query, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading logbooks: " + ex.Message);
                return new DataTable();
            }
        }
    }
}