using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using InternshipTrackerSystem.Models;

namespace InternshipTrackerSystem
{
    public partial class SVApproveRejectReports : Form
    {
        public int SupervisorId { get; set; }
        private DataTable dtReports;
        private ReportManager reportManager;

        public SVApproveRejectReports()
        {
            InitializeComponent();
            this.Load += ApproveRejectReports_Load;
            reportManager = new ReportManager();
        }

        private void ApproveRejectReports_Load(object sender, EventArgs e)
        {
            LoadReports();
            txtSearch.TextChanged += TxtSearch_TextChanged;
        }

        private void LoadReports()
        {
            dtReports = reportManager.LoadReports(SupervisorId);
            dataGridViewReports.DataSource = dtReports;
            StyleGrid();
        }

        private void StyleGrid()
        {
            dataGridViewReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReports.ReadOnly = true;

            if (!dataGridViewReports.Columns.Contains("Status")) return;

            foreach (DataGridViewRow row in dataGridViewReports.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString()?.ToLower();
                if (status == "approved") row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (status == "pending") row.DefaultCellStyle.BackColor = Color.LightYellow;
                else if (status == "rejected") row.DefaultCellStyle.BackColor = Color.LightCoral;
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dtReports == null) return;
            string search = txtSearch.Text.Trim().Replace("'", "''");
            dtReports.DefaultView.RowFilter = $"StudentName LIKE '%{search}%' OR Status LIKE '%{search}%'";
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.SelectedRows.Count == 0) return;
            int reportId = Convert.ToInt32(dataGridViewReports.SelectedRows[0].Cells["ReportID"].Value);
            reportManager.UpdateReportStatus(reportId, "Approved");
            LoadReports();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.SelectedRows.Count == 0) return;
            int reportId = Convert.ToInt32(dataGridViewReports.SelectedRows[0].Cells["ReportID"].Value);
            reportManager.UpdateReportStatus(reportId, "Rejected");
            LoadReports();
        }

        private void btnOpenReport_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.SelectedRows.Count == 0) return;

            string filePath = dataGridViewReports.SelectedRows[0].Cells["FilePath"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("No file path provided.");
                return;
            }

            if (File.Exists(filePath))
            {
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show("Could not open file: " + ex.Message); }
            }
            else
            {
                MessageBox.Show("File not found: " + filePath);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
        }
    }
}
