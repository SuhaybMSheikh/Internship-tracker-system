using System;
using System.Data;
using System.Windows.Forms;
using InternshipTrackerSystem.Models;

namespace InternshipTrackerSystem.Form_Supervisor
{
    public partial class SVRegisterStudentForm : Form
    {
        private int supervisorId;
        private string supervisorName;
        private StudentManager studentManager;

        public SVRegisterStudentForm(int id, string name)
        {
            InitializeComponent();
            supervisorId = id;
            supervisorName = name;
            studentManager = new StudentManager();
        }

        private void SVRegisterStudentForm_Load(object sender, EventArgs e)
        {
            LoadMajors();
            LoadStudents();
        }

        private void LoadMajors()
        {
            comboMajor.Items.Clear();
            comboMajor.Items.AddRange(new string[]
            {
                "Computer Science",
                "Artificial Intelligence",
                "Software Engineering",
                "Data Science",
                "Cybersecurity"
            });
        }

        private void btnBrowseReport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "PDF Files|*.pdf|Word Documents|*.docx|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                    txtReportPath.Text = ofd.FileName;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                comboMajor.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtReportPath.Text))
            {
                MessageBox.Show("Please fill in all fields and upload a report file.");
                return;
            }

            var student = new Student
            {
                Name = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                Major = comboMajor.SelectedItem.ToString(),
                PhoneNumber = txtPhone.Text.Trim(),
                SupervisorID = supervisorId,
                ReportPath = txtReportPath.Text.Trim()
            };

            string result = studentManager.RegisterStudent(student);
            MessageBox.Show(result);
            ClearFields();
            LoadStudents();
        }

        private void LoadStudents()
        {
            dtStudents.DataSource = studentManager.GetStudentsBySupervisor(supervisorId);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtPhone.Clear();
            txtReportPath.Clear();
            comboMajor.SelectedIndex = -1;
        }
    }
}
