using System;
using System.Windows.Forms;
using InternshipTrackerSystem.Models;

namespace InternshipTrackerSystem
{
    public partial class SVLoginForm : Form
    {
        public SVLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            SupervisorLogin login = new SupervisorLogin();
            var result = login.Authenticate(email, password);

            if (result.HasValue)
            {
                int supervisorId = result.Value.Item1;
                string supervisorName = result.Value.Item2;

                SVSupervisorMenu menu = new SVSupervisorMenu(supervisorId, supervisorName);
                menu.Show();
                this.Hide();
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
