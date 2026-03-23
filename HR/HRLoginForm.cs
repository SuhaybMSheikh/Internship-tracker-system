using InternshipTrackerSystem.Helpers;
using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public partial class HRLoginForm : Form
    {
        public HRLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (HRLoginManager.Login(txtEmail.Text.Trim(), txtPassword.Text.Trim()))
            {
                this.Hide();
                HRDashboardForm dash = new HRDashboardForm(this);
                dash.Show();
            }
            else
            {
                this.Hide();
                HRErrorForm err = new HRErrorForm();
                err.Show();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void HRLoginForm_Load(object sender, EventArgs e) { }
    }
}
