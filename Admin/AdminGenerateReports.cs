using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class AdminGenerateReports : Form
    {
        private AdminReportManager reportManager;

        public AdminGenerateReports()
        {
            InitializeComponent();
            reportManager = new AdminReportManager();
        }

        private void AdminGenerateReports_Load(object sender, EventArgs e)
        {
            // Load pending applications
            dgvPending.DataSource = reportManager.GetPendingApplications();

            // Generate charts
            reportManager.FillCharts(chartPlacement, chartAccepted);
        }
    }
}