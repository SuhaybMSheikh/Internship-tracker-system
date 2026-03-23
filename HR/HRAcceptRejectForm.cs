using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public partial class HRAcceptRejectForm : Form
    {
        public HRAcceptRejectForm()
        {
            InitializeComponent();
        }

        private void HRAcceptRejectForm_Load(object sender, EventArgs e)
        {
            dgvAcceptReject.DataSource = HRAcceptRejectManager.GetAcceptRejectApplications();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (dgvAcceptReject.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvAcceptReject.SelectedRows[0].Cells["ApplicationID"].Value);

            if (HRAcceptRejectManager.UpdateApplicationStatus(id, "Accepted"))
                dgvAcceptReject.DataSource = HRAcceptRejectManager.GetAcceptRejectApplications();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvAcceptReject.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvAcceptReject.SelectedRows[0].Cells["ApplicationID"].Value);

            if (HRAcceptRejectManager.UpdateApplicationStatus(id, "Rejected"))
                dgvAcceptReject.DataSource = HRAcceptRejectManager.GetAcceptRejectApplications();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
