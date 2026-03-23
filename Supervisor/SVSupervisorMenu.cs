using System;
using System.Windows.Forms;
using InternshipTrackerSystem.Form_Supervisor;

namespace InternshipTrackerSystem
{
    public partial class SVSupervisorMenu : Form
    {
        private int supervisorId;
        private string supervisorName;

        public SVSupervisorMenu(int id, string name)
        {
            InitializeComponent();
            supervisorId = id;
            supervisorName = name;
            lblWelcome.Text = $"Welcome, {supervisorName}";
        }

        private void btnApproveReports_Click(object sender, EventArgs e)
        {
            SVApproveRejectReports form = new SVApproveRejectReports
            {
                SupervisorId = supervisorId
            };
            form.ShowDialog();
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            SVEvaluateStudentPerformance form = new SVEvaluateStudentPerformance
            {
                SupervisorId = supervisorId
            };
            form.ShowDialog();
        }

        private void btnMonitor_Click(object sender, EventArgs e)
        {
            SVMonitorProgress form = new SVMonitorProgress
            {
                SupervisorId = supervisorId
            };
            form.ShowDialog();
        }

        private void btnRegisterStudent_Click(object sender, EventArgs e)
        {
            SVRegisterStudentForm form = new SVRegisterStudentForm(supervisorId, supervisorName);
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Close menu and return to login
            this.Close();
            SVLoginForm login = new SVLoginForm();
            login.Show();
        }
    }
}
