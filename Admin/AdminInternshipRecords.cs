using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class AdminInternshipRecords : Form
    {
        private InternshipManager internshipManager;

        public AdminInternshipRecords()
        {
            InitializeComponent();
            internshipManager = new InternshipManager();

            // Load internships into DataGridView
            dgvInternships.DataSource = internshipManager.GetAllInternships();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            dgvInternships.DataSource = internshipManager.SearchInternships(search);
        }
    }
}