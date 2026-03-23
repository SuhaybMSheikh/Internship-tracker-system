using InternshipTrackerSystem.Models;
using System;
using System.Data;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class SVEvaluateStudentPerformance : Form
    {
        public int SupervisorId { get; set; }
        private EvaluationManager evaluationManager;

        public SVEvaluateStudentPerformance()
        {
            InitializeComponent();
            this.Load += EvaluateStudentPerformance_Load;
            evaluationManager = new EvaluationManager();
        }

        private void EvaluateStudentPerformance_Load(object sender, EventArgs e)
        {
            LoadStudentsUnderSupervisor();
            dtEvaluationDate.Format = DateTimePickerFormat.Short;
            dtEvaluationDate.Value = DateTime.Now;
        }

        private void LoadStudentsUnderSupervisor()
        {
            DataTable dt = evaluationManager.GetStudentsBySupervisor(SupervisorId);
            comboBoxStudents.DataSource = dt;
            comboBoxStudents.DisplayMember = "Name";
            comboBoxStudents.ValueMember = "StudentID";
            comboBoxStudents.SelectedIndex = -1;
        }

        private void btnSubmitEvaluation_Click(object sender, EventArgs e)
        {
            if (comboBoxStudents.SelectedValue == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            int studentId = Convert.ToInt32(comboBoxStudents.SelectedValue);
            string feedback = txtFeedback.Text.Trim();
            int score = (int)numScore.Value;
            DateTime evalDate = dtEvaluationDate.Value;

            string result = evaluationManager.SaveEvaluation(new Evaluation
            {
                SupervisorID = SupervisorId,
                StudentID = studentId,
                Feedback = feedback,
                Score = score,
                EvaluationDate = evalDate
            });

            MessageBox.Show(result);

            txtFeedback.Clear();
            numScore.Value = numScore.Minimum;
            dtEvaluationDate.Value = DateTime.Now;
        }

        private void btnViewEvaluations_Click(object sender, EventArgs e)
        {
            SVViewEvaluationsForm viewForm = new SVViewEvaluationsForm
            {
                SupervisorId = SupervisorId
            };
            viewForm.ShowDialog();
        }
    }
}
