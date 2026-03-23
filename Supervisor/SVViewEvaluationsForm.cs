using System;
using System.Data;
using System.Windows.Forms;
using InternshipTrackerSystem.Models;

namespace InternshipTrackerSystem
{
    public partial class SVViewEvaluationsForm : Form
    {
        public int StudentId { get; set; }
        public int SupervisorId { get; set; }
        private EvaluationViewer evaluationViewer;

        public SVViewEvaluationsForm()
        {
            InitializeComponent();
            this.Load += ViewEvaluationsForm_Load;
            evaluationViewer = new EvaluationViewer();
        }

        private void ViewEvaluationsForm_Load(object sender, EventArgs e)
        {
            LoadEvaluations();
        }

        private void LoadEvaluations()
        {
            DataTable dt = evaluationViewer.LoadEvaluations(SupervisorId);
            dataGridViewEvaluations.DataSource = dt;
            dataGridViewEvaluations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEvaluations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEvaluations.ReadOnly = true;
        }
    }
}
