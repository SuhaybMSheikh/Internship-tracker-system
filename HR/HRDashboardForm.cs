using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public partial class HRDashboardForm : Form
    {
        private HRLoginForm parentForm;
        public HRDashboardForm(HRLoginForm parent)
        {
            InitializeComponent();
            parentForm = parent;
        }

        private void HRDashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {HRSession.HRName}";
        }

        private void btnPostInternship_Click(object sender, EventArgs e)
        {
            HRPostInternshipForm postForm = new HRPostInternshipForm();
            postForm.Show();
        }

        private void btnReviewApplications_Click(object sender, EventArgs e)
        {
            HRReviewApplicationsForm reviewForm = new HRReviewApplicationsForm();
            reviewForm.Show();
        }

        private void btnAcceptReject_Click(object sender, EventArgs e)
        {
            HRAcceptRejectForm reviewForm = new HRAcceptRejectForm();
            reviewForm.Show();
        }

        private void btnTrackInterns_Click(object sender, EventArgs e)
        {
            HRTrackInternsForm trackForm = new HRTrackInternsForm();
            trackForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            parentForm.Show();
        }
    }
}
