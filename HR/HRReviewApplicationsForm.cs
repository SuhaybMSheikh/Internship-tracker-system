using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public partial class HRReviewApplicationsForm : Form
    {
        public HRReviewApplicationsForm()
        {
            InitializeComponent();
        }

        private void HRReviewApplicationsForm_Load(object sender, EventArgs e)
        {
            dgvApplications.DataSource = HRApplicationsManager.GetApplications();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an application.", "No Selection",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string studentName = dgvApplications.SelectedRows[0].Cells["StudentName"].Value.ToString();
            string email = dgvApplications.SelectedRows[0].Cells["Email"].Value.ToString();
            string major = dgvApplications.SelectedRows[0].Cells["Major"].Value.ToString();
            string internshipTitle = dgvApplications.SelectedRows[0].Cells["InternshipTitle"].Value.ToString();
            string status = dgvApplications.SelectedRows[0].Cells["Status"].Value.ToString();

            string message = $"Student Name: {studentName}\n" +
                             $"Email: {email}\n" +
                             $"Major: {major}\n" +
                             $"Internship: {internshipTitle}\n" +
                             $"Status: {status}";

            MessageBox.Show(message, "Application Details",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
