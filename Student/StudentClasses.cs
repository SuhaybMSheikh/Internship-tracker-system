using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public class StudentSession
    {
        public static int StudentID { get; set; }
        public static string StudentName { get; set; }
    }

    // 1) Login
    public class StudentLogin
    {
        //public StudentSession StudentSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public bool Login(string email, string password)
        {
            string sql = @"SELECT StudentID, Name 
                           FROM dbo.Students 
                           WHERE Email=@e AND [Password]=@p";
            SqlParameter[] p = {
                new SqlParameter("@e", email.Trim()),
                new SqlParameter("@p", password.Trim())
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
                if (dt.Rows.Count == 0) return false;

                StudentSession.StudentID = Convert.ToInt32(dt.Rows[0]["StudentID"]);
                StudentSession.StudentName = dt.Rows[0]["Name"].ToString();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
                return false;
            }
        }
    }

    // 2) GetApplications
    public class StudentGetApplications
    {
        //public StudentCancelApplication StudentCancelApplication
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public StudentGetApplicationDetails StudentGetApplicationDetails
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public StudentGetMyOffers StudentGetMyOffers
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public StudentSession StudentSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public AdminReportManager AdminReportManager
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public DataTable GetApplications()
        {
            string sql = @"SELECT A.ApplicationID, I.Title, A.Status 
                           FROM Applications A
                           JOIN Internships I ON A.InternshipID = I.InternshipID
                           WHERE A.StudentID = @sid";
            SqlParameter[] p = { new SqlParameter("@sid", StudentSession.StudentID) };

            try
            {
                return DatabaseHelper.ExecuteQuery(sql, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading applications: " + ex.Message);
                return new DataTable();
            }
        }
    }

    // 3) CancelApplication
    public class StudentCancelApplication
    {
        public bool CancelApplication(int appId)
        {
            try
            {
                string sql = "UPDATE Applications SET Status = 'Cancelled' WHERE ApplicationID = @id";
                SqlParameter[] p = { new SqlParameter("@id", appId) };
                DatabaseHelper.ExecuteNonQuery(sql, p);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling application: " + ex.Message);
                return false;
            }
        }
    }

    // 4) GetApplicationDetails
    public class StudentGetApplicationDetails
    {
        //public StudentSession StudentSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public string GetApplicationDetails(int appId)
        {
            string details = "";
            string sql = @"
                SELECT 
                    A.ApplicationID,
                    A.Status,
                    A.ApplicationDate,
                    A.DecisionDate,
                    I.Title,
                    I.Description,
                    I.Deadline,
                    C.CompanyName
                FROM dbo.Applications A
                JOIN dbo.Internships I ON A.InternshipID = I.InternshipID
                JOIN dbo.Companies   C ON I.CompanyID = C.CompanyID
                WHERE A.ApplicationID = @id AND A.StudentID = @sid";
            SqlParameter[] p = {
                new SqlParameter("@id", appId),
                new SqlParameter("@sid", StudentSession.StudentID)
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Details not found.");
                    return null;
                }

                DataRow r = dt.Rows[0];
                string title = r["Title"]?.ToString();
                string company = r["CompanyName"]?.ToString();
                string status = r["Status"]?.ToString();
                string applied = Convert.ToDateTime(r["ApplicationDate"]).ToString("yyyy-MM-dd");
                string deadline = r["Deadline"] == DBNull.Value ? "-" : Convert.ToDateTime(r["Deadline"]).ToString("yyyy-MM-dd");
                string decision = r["DecisionDate"] == DBNull.Value ? "-" : Convert.ToDateTime(r["DecisionDate"]).ToString("yyyy-MM-dd");
                string desc = r["Description"]?.ToString();

                details = $"Title: {title}\nCompany: {company}\nStatus: {status}\nApplied On: {applied}\nDeadline: {deadline}\nDecision Date: {decision}\n\nDescription:\n{desc}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading details: " + ex.Message);
            }

            return details;
        }
    }

    // 5) GetMyOffers
    public class StudentGetMyOffers
    {
        //public StudentSession StudentSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public InternshipManager InternshipManager
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public DataTable GetMyOffers()
        {
            string sql = @"
                SELECT A.InternshipID,
                       I.Title + ' - ' + C.CompanyName AS DisplayText
                FROM dbo.Applications A
                JOIN dbo.Internships I ON A.InternshipID = I.InternshipID
                JOIN dbo.Companies   C ON I.CompanyID = C.CompanyID
                WHERE A.StudentID = @sid AND A.[Status] IN ('Pending','Accepted')
                ORDER BY A.ApplicationID DESC";
            SqlParameter[] p = { new SqlParameter("@sid", StudentSession.StudentID) };

            try
            {
                return DatabaseHelper.ExecuteQuery(sql, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading offers: " + ex.Message);
                return new DataTable();
            }
        }
    }

    // 6) UploadLogbook
    public class StudentUploadLogbook
    {
        //public Models.LogbookViewer LogbookViewer
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public StudentSession StudentSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public bool UploadLogbook(int internshipId, int weekNumber, string notes, string filePath)
        {
            try
            {
                string sql = @"INSERT INTO dbo.Logbooks (StudentID, InternshipID, WeekNumber, Notes, FilePath)
                               VALUES (@sid, @iid, @week, @notes, @path)";
                SqlParameter[] p = {
                    new SqlParameter("@sid", StudentSession.StudentID),
                    new SqlParameter("@iid", internshipId),
                    new SqlParameter("@week", weekNumber),
                    new SqlParameter("@notes", notes),
                    new SqlParameter("@path", filePath)
                };
                DatabaseHelper.ExecuteNonQuery(sql, p);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Upload failed: " + ex.Message);
                return false;
            }
        }
    }
}
