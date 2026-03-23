using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Models;

namespace InternshipTrackerSystem
{
    public partial class SVMonitorProgress : Form
    {
        public int SupervisorId { get; set; }
        private DataTable dtProgress;
        private ProgressManager progressManager;

        public SVMonitorProgress()
        {
            InitializeComponent();
            this.Load += MonitorProgress_Load;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            progressManager = new ProgressManager();
        }

        private void MonitorProgress_Load(object sender, EventArgs e)
        {
            LoadProgress();
        }

        private void LoadProgress()
        {
            dtProgress = progressManager.LoadProgress(SupervisorId);
            dataGridViewProgress.DataSource = dtProgress;
            StyleGrid();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dtProgress == null) return;
            string search = txtSearch.Text.Trim();
            dtProgress.DefaultView.RowFilter =
                $"StudentName LIKE '%{search}%' OR ApplicationStatus LIKE '%{search}%'";
        }

        private void StyleGrid()
        {
            dataGridViewProgress.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProgress.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProgress.ReadOnly = true;

            if (!dataGridViewProgress.Columns.Contains("ApplicationStatus")) return;

            foreach (DataGridViewRow row in dataGridViewProgress.Rows)
            {
                string status = row.Cells["ApplicationStatus"].Value?.ToString()?.ToLower();
                if (status == "accepted") row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (status == "pending") row.DefaultCellStyle.BackColor = Color.LightYellow;
                else if (status == "rejected") row.DefaultCellStyle.BackColor = Color.LightCoral;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProgress();
        }

        private void btnViewEvaluations_Click(object sender, EventArgs e)
        {
            if (dataGridViewProgress.SelectedRows.Count == 0) return;

            int studentId = Convert.ToInt32(dataGridViewProgress.SelectedRows[0].Cells["StudentID"].Value);
            SVViewEvaluationsForm evalForm = new SVViewEvaluationsForm
            {
                StudentId = studentId,
                SupervisorId = SupervisorId
            };
            evalForm.ShowDialog();
        }

        private void btnViewLogbook_Click(object sender, EventArgs e)
        {
            if (dataGridViewProgress.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student first.");
                return;
            }

            int studentId = Convert.ToInt32(dataGridViewProgress.SelectedRows[0].Cells["StudentID"].Value);

            SVViewLogbooksForm logForm = new SVViewLogbooksForm
            {
                StudentId = studentId,
                SupervisorId = SupervisorId
            };
            logForm.ShowDialog();
        }
    }
}
