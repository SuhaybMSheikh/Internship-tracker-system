using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace InternshipTrackerSystem
{
    public partial class AdminDashboard : Form
    {
        private string adminName;
        private AdminManager adminManager;

        public AdminDashboard(string name)
        {
            InitializeComponent();

            // Save admin info and initialize manager
            adminName = name;
            adminManager = new AdminManager();

            // Update welcome label dynamically
            lblWelcome.Text = $"Welcome {adminName}";
        }

        // Open Manage Users form
        private void btnUsers_Click(object sender, EventArgs e)
        {
            try
            {
                AdminManageUsers userForm = new AdminManageUsers();
                userForm.Show(); // non-blocking
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Users form: " + ex.Message);
            }
        }

        // Open Internship Records form
        private void btnRecords_Click(object sender, EventArgs e)
        {
            try
            {
                AdminInternshipRecords recordsForm = new AdminInternshipRecords();
                recordsForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Records form: " + ex.Message);
            }
        }

        // Open Reports form
        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                AdminGenerateReports reportForm = new AdminGenerateReports();
                reportForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Reports form: " + ex.Message);
            }
        }

        // Logout functionality
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Confirm before logout
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                AdminLoginForm loginForm = new AdminLoginForm();
                loginForm.Show();
            }
        }

        // Optional: Ensure dashboard closes properly on exit
        private void AdminDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); // close entire application if dashboard is closed
        }
    }
}