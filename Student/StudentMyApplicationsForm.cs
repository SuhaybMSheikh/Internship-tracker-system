using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class frmMyApplications : Form
    {
        private readonly Helpers.StudentGetApplications loader = new Helpers.StudentGetApplications();
        private readonly Helpers.StudentCancelApplication canceller = new Helpers.StudentCancelApplication();
        private readonly Helpers.StudentGetApplicationDetails detailsFetcher = new Helpers.StudentGetApplicationDetails();

        public frmMyApplications()
        {
            InitializeComponent();
        }

        private void frmMyApplications_Load(object sender, EventArgs e)
        {
            dgvApplications.DataSource = loader.GetApplications();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null)
            {
                MessageBox.Show("Please select an application to cancel.");
                return;
            }

            int appId = Convert.ToInt32(dgvApplications.CurrentRow.Cells["ApplicationID"].Value);
            DialogResult confirm = MessageBox.Show("Are you sure you want to cancel this application?",
                                                   "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.No) return;

            if (canceller.CancelApplication(appId))
            {
                MessageBox.Show("Application cancelled successfully!");
                dgvApplications.DataSource = loader.GetApplications();
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null)
            {
                MessageBox.Show("Please select an application first.");
                return;
            }

            int appId = Convert.ToInt32(dgvApplications.CurrentRow.Cells["ApplicationID"].Value);
            string details = detailsFetcher.GetApplicationDetails(appId);
            if (!string.IsNullOrEmpty(details))
            {
                MessageBox.Show(details, "Application Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
