using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class StudentfrmLogin : Form
    {
        public StudentfrmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter email and password.");
                return;
            }

            var login = new Helpers.StudentLogin();
            if (login.Login(txtUsername.Text, txtPassword.Text))
            {
                frmStudentHome home = new frmStudentHome();
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
