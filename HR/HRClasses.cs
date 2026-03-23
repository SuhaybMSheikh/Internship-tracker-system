using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Helpers;

namespace InternshipTrackerSystem.Helpers
{
    // SESSION CLASS
    public class HRSession
    {
        public static int CompanyID { get; set; }
        public static string CompanyName { get; set; }
        public static string HRName { get; set; }
    }

    // LOGIN FEATURE
    public class HRLoginManager
    {
        //public HRSession HRSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public static bool Login(string email, string password)
        {
            string sql = "SELECT CompanyID, CompanyName, HRName FROM Companies WHERE Email=@Email AND Password=@Password";
            SqlParameter[] p = {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
                if (dt.Rows.Count > 0)
                {
                    HRSession.CompanyID = Convert.ToInt32(dt.Rows[0]["CompanyID"]);
                    HRSession.CompanyName = dt.Rows[0]["CompanyName"].ToString();
                    HRSession.HRName = dt.Rows[0]["HRName"] == DBNull.Value ? "" : dt.Rows[0]["HRName"].ToString();
                    return true;
                }
                else return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message);
                return false;
            }
        }
    }

    // POST INTERNSHIPS FEATURE
    public class HRInternshipPostingManager
    {
        //public HRApplicationsManager HRApplicationsManager
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public HRSession HRSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public static bool PostInternship(string title, string description, DateTime deadline, int slots)
        {
            try
            {
                string sql = @"
                    INSERT INTO Internships (CompanyID, Title, Description, Deadline, PostedDate, SlotsAvailable)
                    VALUES (@CompanyID, @Title, @Description, @Deadline, GETDATE(), @Slots)";

                SqlParameter[] p = {
                    new SqlParameter("@CompanyID", HRSession.CompanyID),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@Description", description),
                    new SqlParameter("@Deadline", deadline),
                    new SqlParameter("@Slots", slots)
                };

                DatabaseHelper.ExecuteNonQuery(sql, p);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error posting internship:\n" + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }

    // APPLICATION REVIEW FEATURE
    public class HRApplicationsManager
    {
        //public HRSession HRSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public static DataTable GetApplications()
        {
            string sql = @"
                SELECT a.ApplicationID, s.Name AS StudentName, s.Email, s.Major,
                       i.Title AS InternshipTitle, a.Status
                FROM Applications a
                INNER JOIN Students s ON a.StudentID = s.StudentID
                INNER JOIN Internships i ON a.InternshipID = i.InternshipID
                WHERE i.CompanyID = @CompanyID";

            SqlParameter[] p = { new SqlParameter("@CompanyID", HRSession.CompanyID) };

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

    // ACCEPT / REJECT FEATURE
    public class HRAcceptRejectManager
    {
        //public HRApplicationsManager HRApplicationsManager
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public HRSession HRSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public static DataTable GetAcceptRejectApplications()
        {
            string sql = @"
                SELECT a.ApplicationID, s.Name AS StudentName, s.Email,
                       i.Title AS InternshipTitle, a.Status
                FROM Applications a
                INNER JOIN Students s ON a.StudentID = s.StudentID
                INNER JOIN Internships i ON a.InternshipID = i.InternshipID
                WHERE i.CompanyID = @CompanyID";

            SqlParameter[] p = { new SqlParameter("@CompanyID", HRSession.CompanyID) };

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

        public static bool UpdateApplicationStatus(int applicationID, string newStatus)
        {
            try
            {
                string sql = "UPDATE Applications SET Status=@Status, DecisionDate=GETDATE() WHERE ApplicationID=@ApplicationID";

                SqlParameter[] p = {
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@ApplicationID", applicationID)
                };

                DatabaseHelper.ExecuteNonQuery(sql, p);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message);
                return false;
            }
        }
    }

    // TRACK ACCEPTED INTERNS FEATURE
    public class HRInternTrackingManager
    {
        //public HRApplicationsManager HRApplicationsManager
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        //public HRSession HRSession
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public static DataTable GetAcceptedInterns()
        {
            string sql = @"
                SELECT s.Name AS StudentName,
                       s.Email,
                       s.Major,
                       i.Title AS InternshipTitle,
                       a.ApplicationDate,
                       a.DecisionDate
                FROM Applications a
                INNER JOIN Students s ON a.StudentID = s.StudentID
                INNER JOIN Internships i ON a.InternshipID = i.InternshipID
                WHERE a.Status='Accepted' AND i.CompanyID=@CompanyID
                ORDER BY a.DecisionDate DESC";

            SqlParameter[] p = { new SqlParameter("@CompanyID", HRSession.CompanyID) };

            try
            {
                return DatabaseHelper.ExecuteQuery(sql, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading interns: " + ex.Message);
                return new DataTable();
            }
        }
    }
}
