using System;
using System.Data;
using System.Windows.Forms;
using InternshipTrackerSystem.Models;

namespace InternshipTrackerSystem
{
    public partial class SVViewLogbooksForm : Form
    {
        public int StudentId { get; set; }
        public int SupervisorId { get; set; }
        private LogbookViewer logbookViewer;

        public SVViewLogbooksForm()
        {
            InitializeComponent();
            this.Load += ViewLogbooksForm_Load;
            logbookViewer = new LogbookViewer();
        }

        private void ViewLogbooksForm_Load(object sender, EventArgs e)
        {
            LoadLogbooks();
        }

        private void LoadLogbooks()
        {
            DataTable dt = logbookViewer.LoadLogbooks(StudentId, SupervisorId);
            dataGridViewLogbooks.DataSource = dt;
            dataGridViewLogbooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLogbooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLogbooks.ReadOnly = true;
        }

        private void btnViewLogbook_Click(object sender, EventArgs e)
        {
            if (dataGridViewLogbooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a logbook first.");
                return;
            }

            // FilePath of the selected row
            string filePath = dataGridViewLogbooks.SelectedRows[0].Cells["FilePath"].Value?.ToString();

            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                MessageBox.Show("The logbook file does not exist.");
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open the logbook file: " + ex.Message);
            }
        }
    }
}