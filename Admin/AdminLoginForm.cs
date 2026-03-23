using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class AdminLoginForm : Form
    {
        private AdminManager adminManager;

        public AdminLoginForm()
        {
            InitializeComponent();
            adminManager = new AdminManager(); // Initialize AdminManager for login
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter email and password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate login via AdminManager
            if (adminManager.Login(email, password))
            {
                // Pass the Admin email as identifier to Dashboard
                AdminDashboard dashboard = new AdminDashboard(email);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password!", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (adminManager.Login(email, password))
            {
                string adminName = adminManager.GetAdminName(email); // fetch name
                AdminDashboard dashboard = new AdminDashboard(adminName);
                dashboard.Show();
                this.Hide();
            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
