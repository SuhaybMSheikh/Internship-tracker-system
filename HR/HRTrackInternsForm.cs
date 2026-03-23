using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public partial class HRTrackInternsForm : Form
    {
        public HRTrackInternsForm()
        {
            InitializeComponent();
        }

        private void HRTrackInternsForm_Load(object sender, EventArgs e)
        {
            dgvInterns.DataSource = HRInternTrackingManager.GetAcceptedInterns();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
