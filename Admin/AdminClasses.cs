using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using InternshipTrackerSystem.Helpers;

namespace InternshipTrackerSystem
{
    // =================== ADMIN LOGIN / AUTH ===================
    public class AdminManager
    {
        //public AdminStudentManager AdminStudentManager
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public bool Login(string email, string password)
        {
            string query = "SELECT COUNT(*) AS C FROM Admins WHERE Email=@Email AND Password=@Password";
            SqlParameter[] p = {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, p);
                if (dt.Rows.Count > 0)
                {
                    int result = Convert.ToInt32(dt.Rows[0]["C"]);
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            return false;
        }

        public string GetAdminName(string email)
        {
            string query = "SELECT Name FROM Admins WHERE Email=@Email";
            SqlParameter[] p = { new SqlParameter("@Email", email) };
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, p);
                if (dt.Rows.Count > 0)
                    return dt.Rows[0]["Name"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            return email;
        }
    }

    // =================== STUDENT MANAGEMENT ===================
    public class AdminStudentManager
    {
        //public Models.Student Student
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public DataTable GetAllStudents()
        {
            string query = "SELECT StudentID, Name, Email, Major, PhoneNumber FROM Students";
            try { return DatabaseHelper.ExecuteQuery(query); }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); return new DataTable(); }
        }
    }

    // =================== COMPANY MANAGEMENT ===================
    public class CompanyManager
    {
        public Models.Student Student
        {
            get => default;
            set
            {
            }
        }

        public DataTable GetAllCompanies()
        {
            string query = "SELECT CompanyID, CompanyName, Email, Industry, Location FROM Companies";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public void AddCompany(string name, string email)
        {
            string query = "INSERT INTO Companies (CompanyName, ContactEmail) VALUES (@n, @c)";
            SqlParameter[] p = { new SqlParameter("@n", name), new SqlParameter("@c", email) };
            DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public void UpdateCompany(int id, string name, string email)
        {
            string query = "UPDATE Companies SET CompanyName=@n, ContactEmail=@c WHERE CompanyID=@id";
            SqlParameter[] p = {
                new SqlParameter("@id", id),
                new SqlParameter("@n", name),
                new SqlParameter("@c", email)
            };
            DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public void DeleteCompany(int id)
        {
            string query = "DELETE FROM Companies WHERE CompanyID=@id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            DatabaseHelper.ExecuteNonQuery(query, p);
        }
    }

    // =================== SUPERVISOR MANAGEMENT ===================
    public class SupervisorManager
    {
        //public Models.Student Student
        //{
        //    get => default;
        //    set
        //    {
        //    }
        //}

        public DataTable GetAllSupervisors()
        {
            string query = "SELECT SupervisorID, Name, Email FROM Supervisors";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public void AddSupervisor(string name, string email)
        {
            string query = "INSERT INTO Supervisors (Name, Email) VALUES (@n, @e)";
            SqlParameter[] p = { new SqlParameter("@n", name), new SqlParameter("@e", email) };
            DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public void UpdateSupervisor(int id, string name, string email)
        {
            string query = "UPDATE Supervisors SET Name=@n, Email=@e WHERE SupervisorID=@id";
            SqlParameter[] p = {
                new SqlParameter("@id", id),
                new SqlParameter("@n", name),
                new SqlParameter("@e", email)
            };
            DatabaseHelper.ExecuteNonQuery(query, p);
        }

        public void DeleteSupervisor(int id)
        {
            string query = "DELETE FROM Supervisors WHERE SupervisorID=@id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            DatabaseHelper.ExecuteNonQuery(query, p);
        }
    }

    // =================== INTERNSHIP RECORDS MANAGEMENT ===================
    public class InternshipManager
    {
        private DataTable dtInternships;

        public DataTable GetAllInternships()
        {
            string query = @"
                SELECT 
                    s.Name AS Student,
                    c.CompanyName AS Company,
                    a.Status AS Status,
                    i.PostedDate AS PostedDate,
                    i.Deadline AS Deadline
                FROM Applications a
                JOIN Students s ON a.StudentID = s.StudentID
                JOIN Internships i ON a.InternshipID = i.InternshipID
                JOIN Companies c ON i.CompanyID = c.CompanyID
                ORDER BY s.Name;";
            dtInternships = DatabaseHelper.ExecuteQuery(query);
            return dtInternships;
        }

        public DataTable SearchInternships(string search)
        {
            if (string.IsNullOrEmpty(search)) return dtInternships;
            DataView dv = new DataView(dtInternships);
            dv.RowFilter = $"Student LIKE '%{search}%' OR Company LIKE '%{search}%' OR Status LIKE '%{search}%'";
            return dv.ToTable();
        }
    }

    // =================== REPORT MANAGEMENT ===================
    public class AdminReportManager
    {
        public DataTable GetPendingApplications()
        {
            string query = @"
                SELECT s.Name AS Student, c.CompanyName AS Company, a.Status
                FROM Applications a
                JOIN Students s ON a.StudentID = s.StudentID
                JOIN Internships i ON a.InternshipID = i.InternshipID
                JOIN Companies c ON i.CompanyID = c.CompanyID
                WHERE a.Status IN ('Pending', 'Accepted', 'Rejected')";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public void FillCharts(Chart chartPlacement, Chart chartAccepted)
        {
            int accepted = 0, pending = 0, rejected = 0;
            string query = "SELECT Status, COUNT(*) AS Count FROM Applications GROUP BY Status";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                string status = row["Status"].ToString().ToLower();
                int count = Convert.ToInt32(row["Count"]);

                if (status.Contains("accept")) accepted = count;
                else if (status.Contains("pending")) pending = count;
                else if (status.Contains("reject")) rejected = count;
            }

            chartPlacement.Series.Clear();
            Series s1 = new Series("PlacementStats")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };
            s1.Points.AddXY("Accepted", accepted);
            s1.Points.AddXY("Pending", pending);
            s1.Points.AddXY("Rejected", rejected);
            chartPlacement.Series.Add(s1);
            chartPlacement.Titles.Clear();
            chartPlacement.Titles.Add("Placement Summary");

            chartAccepted.Series.Clear();
            Series s2 = new Series("ApplicationStatus")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };
            s2.Points.AddXY("Accepted", accepted);
            s2.Points.AddXY("Pending", pending);
            s2.Points.AddXY("Rejected", rejected);
            chartAccepted.Series.Add(s2);
            chartAccepted.Titles.Clear();
            chartAccepted.Titles.Add("Application Status Overview");
        }
    }
}