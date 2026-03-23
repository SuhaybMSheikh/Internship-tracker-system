using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Helpers;
using Session = InternshipTrackerSystem.Helpers.StudentSession;

namespace InternshipTrackerSystem
{
    public partial class frmBrowseOffers : Form
    {
        private readonly string connStr =
            @"Data Source=SUHAYB-ENVY\SQLEXPRESS;Initial Catalog=InternshipDB;Integrated Security=True";

        public frmBrowseOffers()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadOffers();
        }

        private void LoadOffers()
        {
            string sql = @"
                SELECT I.InternshipID, I.Title, C.CompanyName, I.Description, I.Deadline
                FROM Internships I
                JOIN Companies C ON I.CompanyID = C.CompanyID
                WHERE I.SlotsAvailable > 0";

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                dgvOffers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading offers: " + ex.Message);
            }
        }

        private void frmBrowseOffers_Load(object sender, EventArgs e)
        {
            LoadOffers();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (dgvOffers.CurrentRow == null)
            {
                MessageBox.Show("Please select an offer first.");
                return;
            }

            if (Session.StudentID <= 0)
            {
                MessageBox.Show("Please login again.");
                return;
            }

            object idVal = dgvOffers.CurrentRow?.Cells["InternshipID"]?.Value;
            if (idVal == null || idVal == DBNull.Value)
            {
                MessageBox.Show("Invalid selection.");
                return;
            }
            int internshipId = Convert.ToInt32(idVal);
            int studentId = Session.StudentID;

            string sql = @"
                IF NOT EXISTS (
                    SELECT 1 FROM dbo.Applications
                    WHERE StudentID=@s AND InternshipID=@i AND [Status] <> 'Cancelled'
                )
                BEGIN
                    INSERT INTO dbo.Applications (StudentID, InternshipID, [Status])
                    VALUES (@s, @i, 'Pending');
                END";

            try
            {
                SqlParameter[] p = {
                    new SqlParameter("@s", Session.StudentID),
                    new SqlParameter("@i", internshipId)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sql, p);

                MessageBox.Show(rows > 0
                    ? "Application submitted."
                    : "You already applied to this offer.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
